using System;
using System.Collections.Generic;

namespace ET.Client
{
    /// <summary>在独立的占格快照上求解当前关卡，提示和试排都不写入真实棋盘。</summary>
    public static class PuzzleHintHelper
    {
        /// <summary>优先提示托盘拼图的落点。现有摆法无解时，从完整解中选出一块已放拼图和它的调整目标。</summary>
        /// <returns>加载中、拖拽中、已通关或没有可用提示时返回 false。</returns>
        public static bool TryGetHint(this Grid grid, out PuzzleHint hint)
        {
            hint = FindHint(grid, null);
            return hint.Kind != PuzzleHintKind.None;
        }

        /// <summary>棋盘变化后保留仍然可用的虚影。已命中目标或改用另一种可行摆法时结束调整提示。</summary>
        public static bool CanKeepHint(this Grid grid, PuzzleHint target)
        {
            Puzzle piece = grid.GetPuzzle(target.PuzzleId);
            if (piece == null || piece.GetComponent<PuzzleRevealComponent>()?.IsLocked == true) return false;
            if (piece.State == PuzzleState.Tray)
            {
                if (target.Kind == PuzzleHintKind.ReturnToTray) return false;
                target.Kind = PuzzleHintKind.Placement;
                return FindHint(grid, target).Kind == PuzzleHintKind.Placement;
            }
            if (piece.State != PuzzleState.Placed || target.Kind == PuzzleHintKind.Placement) return false;
            if (target.Kind == PuzzleHintKind.Adjustment && !CanMoveDirectly(grid, target)) return false;
            PuzzleHint next = FindHint(grid, null);
            if (next.Kind != target.Kind || next.PuzzleId != target.PuzzleId) return false;
            return target.Kind == PuzzleHintKind.ReturnToTray || next.Cells.AsSpan().SequenceEqual(target.Cells);
        }

        /// <summary>先固定所有已占格求解。验证已有虚影只检查原落点，玩家主动请求才尝试找出需要调整的拼图。</summary>
        private static PuzzleHint FindHint(Grid grid, PuzzleHint? current)
        {
            if (grid == null || !grid.IsReady || grid.CompletionPublished || grid.IsCompleted()) return default;

            var pieces = new List<Puzzle>();
            var placed = new List<Puzzle>();
            foreach (Entity child in grid.Children.Values)
            {
                if (child is not Puzzle piece) continue;
                if (piece.State == PuzzleState.Dragging) return default;
                if (piece.State == PuzzleState.Tray && piece.Id != current?.PuzzleId) pieces.Add(piece);
                if (piece.State == PuzzleState.Placed && !current.HasValue) placed.Add(piece);
            }
            pieces.Sort((a, b) => a.LayoutIndex.CompareTo(b.LayoutIndex));

            var covered = new bool[grid.Width * grid.Height];
            var options = new List<PuzzleHint>[covered.Length];
            for (int i = 0; i < covered.Length; ++i)
            {
                Slot slot = grid.GetSlot(i % grid.Width, i / grid.Width);
                covered[i] = slot == null || !slot.IsPlaceable() || slot.IsOccupied();
                // 落点表只排除永久禁放格。试排时用 covered 保持当前占格，调整试算可复用同一张表。
                if (slot != null && slot.IsPlaceable()) options[i] = new List<PuzzleHint>();
            }
            if (current is PuzzleHint target)
            {
                if (Overlaps(target.Cells, covered)) return default;
                foreach (int cell in target.Cells) covered[cell] = true;
            }

            foreach (Puzzle piece in pieces)
            {
                CollectPlacements(grid, piece, options);
            }

            var used = new HashSet<long>();
            var released = new List<PuzzleHint>();
            PuzzleHint trayFallback = default;
            PuzzleHint? solution = Fill(0, current.GetValueOrDefault());
            if (solution.HasValue) return solution.Value;
            if (placed.Count == 0) return default;

            placed.Sort((a, b) => a.LayoutIndex.CompareTo(b.LayoutIndex));
            var fixedPieces = new List<PuzzleHint>(placed.Count);
            foreach (Puzzle piece in placed)
            {
                PuzzleHint original = CollectPlacements(grid, piece, options);
                if (original.Cells == null) return default;
                used.Add(piece.Id);
                fixedPieces.Add(original);
            }
            for (int count = 1; count <= fixedPieces.Count; ++count)
            {
                PuzzleHint? move = TryRelease(0, count);
                if (move.HasValue) return move.Value;
                if (trayFallback.Kind == PuzzleHintKind.ReturnToTray) return trayFallback;
            }
            return default;

            /// <summary>临时释放一组已放拼图，从同一个完整解中同时取得要移动的实例、目标格和朝向。</summary>
            PuzzleHint? TryRelease(int start, int count)
            {
                for (int i = start; i <= fixedPieces.Count - count; ++i)
                {
                    PuzzleHint original = fixedPieces[i];
                    SetCovered(original, false);
                    released.Add(original);
                    PuzzleHint? move = count == 1 ? Fill(0, default) : TryRelease(i + 1, count - 1);
                    if (move.HasValue) return move;
                    released.RemoveAt(released.Count - 1);
                    SetCovered(original, true);
                }
                return null;
            }

            /// <summary>只返回能填满棋盘的路径。调整时跳过托盘拼图，优先选现在就能移入目标格的已放拼图。</summary>
            PuzzleHint? Fill(int index, PuzzleHint first)
            {
                while (index < covered.Length && covered[index]) ++index;
                if (index == covered.Length)
                {
                    if (released.Count == 0 || first.Kind == PuzzleHintKind.Adjustment) return first;

                    // 这组解中只有多余拼图或相互阻挡的落点。记下回托盘的第一步，继续寻找可直接换位的解。
                    if (trayFallback.Kind == PuzzleHintKind.None)
                    {
                        PuzzleHint remove = released[0];
                        foreach (PuzzleHint original in released)
                        {
                            if (used.Contains(original.PuzzleId)) continue;
                            remove = original;
                            break;
                        }
                        trayFallback = new PuzzleHint
                        {
                            Kind = PuzzleHintKind.ReturnToTray, PuzzleId = remove.PuzzleId, Rotation = remove.Rotation
                        };
                    }
                    return null;
                }

                foreach (PuzzleHint candidate in options[index])
                {
                    if (used.Contains(candidate.PuzzleId) || Overlaps(candidate.Cells, covered)) continue;
                    PuzzleHint next = first;
                    if (first.Kind == PuzzleHintKind.None)
                    {
                        if (released.Count == 0)
                        {
                            if (grid.GetPuzzle(candidate.PuzzleId).GetComponent<PuzzleRevealComponent>()?.IsLocked != true) next = candidate;
                        }
                        else if (candidate.Kind == PuzzleHintKind.Adjustment && CanMoveDirectly(grid, candidate))
                        {
                            next = candidate;
                        }
                    }
                    SetCovered(candidate, true);
                    PuzzleHint? result = Fill(index + 1, next);
                    if (result.HasValue) return result;
                    SetCovered(candidate, false);
                }
                return null;
            }

            /// <summary>成对更新拼图实例和目标格的临时占用，回溯时恢复。</summary>
            void SetCovered(PuzzleHint placement, bool value)
            {
                if (value) used.Add(placement.PuzzleId);
                else used.Remove(placement.PuzzleId);
                foreach (int cell in placement.Cells) covered[cell] = value;
            }
        }

        /// <summary>目标格可以与自身重合，但至少要有一格发生变化，且不能要求玩家把拼图压在另一块上。</summary>
        private static bool CanMoveDirectly(Grid grid, PuzzleHint candidate)
        {
            bool changed = false;
            foreach (int cell in candidate.Cells)
            {
                Puzzle owner = grid.GetSlot(cell % grid.Width, cell / grid.Width).GetBindingPuzzle();
                if (owner == null) changed = true;
                else if (owner.Id != candidate.PuzzleId) return false;
            }
            return changed;
        }

        /// <summary>枚举四种朝向的合法落点，保留原拼图来源及棋盘上已有的覆盖范围。</summary>
        private static PuzzleHint CollectPlacements(Grid grid, Puzzle piece, List<PuzzleHint>[] options)
        {
            if (piece.GetOriginSlot() == null) return default;
            PuzzleHint original = default;
            var cells = new int[piece.ChildrenCount()];
            for (int turn = 0; turn < 4; ++turn)
            {
                var rotation = (PuzzleRotation)(((int)piece.Rotation + turn) & 3);
                for (int anchor = 0; anchor < options.Length; ++anchor)
                {
                    if (options[anchor] == null) continue;
                    int x = anchor % grid.Width;
                    int y = anchor / grid.Width;
                    int count = 0;
                    foreach (Entity child in piece.Children.Values)
                    {
                        if (child is not Slot slot) continue;
                        PuzzleSystem.RotateOffset(slot.X, slot.Y, rotation, out int dx, out int dy);
                        if (!grid.Contains(x + dx, y + dy)) break;
                        int cell = (y + dy) * grid.Width + x + dx;
                        if (options[cell] == null) break;
                        cells[count++] = cell;
                    }
                    if (count != cells.Length) continue;
                    Array.Sort(cells);
                    List<PuzzleHint> choices = options[cells[0]];
                    if (IsDuplicate(choices, piece.Id, cells)) continue;

                    var placement = new PuzzleHint
                    {
                        Kind = piece.State == PuzzleState.Placed ? PuzzleHintKind.Adjustment : PuzzleHintKind.Placement,
                        PuzzleId = piece.Id, AnchorX = x, AnchorY = y, Rotation = rotation, Cells = cells
                    };
                    choices.Add(placement);
                    if (piece.State == PuzzleState.Placed && turn == 0 && x == piece.AnchorX && y == piece.AnchorY)
                    {
                        original = placement;
                    }
                    cells = new int[cells.Length];
                }
            }
            return original;
        }

        /// <summary>合并同一实例因旋转对称产生的相同覆盖范围，不合并关卡中的同款实例。</summary>
        private static bool IsDuplicate(List<PuzzleHint> choices, long puzzleId, int[] cells)
        {
            for (int i = choices.Count - 1; i >= 0 && choices[i].PuzzleId == puzzleId; --i)
            {
                if (choices[i].Cells.AsSpan().SequenceEqual(cells)) return true;
            }
            return false;
        }

        /// <summary>检查候选形状是否与快照中已使用的格子相交。</summary>
        private static bool Overlaps(int[] cells, bool[] covered)
        {
            foreach (int cell in cells)
            {
                if (covered[cell]) return true;
            }
            return false;
        }
    }
}
