namespace Jiantou.ArrowEscape
{
    public static class ArrowEscapeLevelPackFactory
    {
        public static LevelPackData Create()
        {
            return new LevelPackData
            {
                levels = new[]
                {
                    new LevelData
                    {
                        id = "level_01",
                        title = "Open Lanes",
                        hint = "Start by tapping an arrow with a clear route to the edge.",
                        width = 4,
                        height = 4,
                        optimalSteps = 2,
                        units = new[]
                        {
                            Unit("A", "#F05A40", "right", Cell(1, 2), Cell(0, 2)),
                            Unit("B", "#3498DB", "up", Cell(3, 1), Cell(3, 0))
                        }
                    },
                    new LevelData
                    {
                        id = "level_02",
                        title = "Break The Chain",
                        hint = "One escape can free the entire lane for someone else.",
                        width = 5,
                        height = 5,
                        optimalSteps = 3,
                        units = new[]
                        {
                            Unit("A", "#2ECC71", "up", Cell(2, 3), Cell(2, 2)),
                            Unit("B", "#F1C40F", "right", Cell(1, 2), Cell(0, 2)),
                            Unit("C", "#9B59B6", "left", Cell(4, 0), Cell(4, 1))
                        }
                    },
                    new LevelData
                    {
                        id = "level_03",
                        title = "Cross Pressure",
                        hint = "Clear the vertical blocker before the horizontal pair.",
                        width = 6,
                        height = 6,
                        optimalSteps = 4,
                        units = new[]
                        {
                            Unit("A", "#E67E22", "up", Cell(2, 4), Cell(2, 3), Cell(2, 2)),
                            Unit("B", "#3498DB", "right", Cell(1, 3), Cell(0, 3)),
                            Unit("C", "#E84393", "left", Cell(4, 2), Cell(5, 2)),
                            Unit("D", "#2ECC71", "down", Cell(5, 5), Cell(5, 4))
                        }
                    },
                    new LevelData
                    {
                        id = "level_04",
                        title = "False Start",
                        hint = "Two arrows look free, but only one opens the rest cleanly.",
                        width = 6,
                        height = 6,
                        optimalSteps = 5,
                        units = new[]
                        {
                            Unit("A", "#F05A40", "up", Cell(3, 4), Cell(3, 3), Cell(3, 2)),
                            Unit("B", "#2D98DA", "right", Cell(1, 3), Cell(0, 3)),
                            Unit("C", "#F1C40F", "left", Cell(5, 2), Cell(5, 1)),
                            Unit("D", "#9B59B6", "down", Cell(2, 1), Cell(2, 2)),
                            Unit("E", "#27AE60", "right", Cell(4, 5), Cell(3, 5))
                        }
                    },
                    new LevelData
                    {
                        id = "level_05",
                        title = "Dense Exit",
                        hint = "Read every lane. Tail segments are blockers too.",
                        width = 7,
                        height = 6,
                        optimalSteps = 6,
                        units = new[]
                        {
                            Unit("A", "#16A085", "up", Cell(3, 4), Cell(3, 3), Cell(3, 2)),
                            Unit("B", "#E67E22", "right", Cell(1, 3), Cell(0, 3)),
                            Unit("C", "#8E44AD", "left", Cell(5, 2), Cell(6, 2)),
                            Unit("D", "#F1C40F", "down", Cell(2, 1), Cell(2, 2)),
                            Unit("E", "#E74C3C", "right", Cell(5, 5), Cell(4, 5), Cell(3, 5)),
                            Unit("F", "#3498DB", "up", Cell(0, 1), Cell(0, 0))
                        }
                    },
                    new LevelData
                    {
                        id = "level_06",
                        title = "Long Bend",
                        hint = "Long tails start to curve. Clear the top lane first.",
                        width = 8,
                        height = 7,
                        optimalSteps = 5,
                        units = new[]
                        {
                            Unit("A", "#E74C3C", "right", Cell(5, 6), Cell(4, 6), Cell(3, 6), Cell(3, 5)),
                            Unit("B", "#27AE60", "up", Cell(3, 4), Cell(3, 3), Cell(2, 3), Cell(2, 2)),
                            Unit("C", "#8E44AD", "left", Cell(6, 3), Cell(7, 3), Cell(7, 2), Cell(6, 2)),
                            Unit("D", "#F1C40F", "down", Cell(4, 1), Cell(4, 2), Cell(5, 2), Cell(5, 3)),
                            Unit("E", "#3498DB", "right", Cell(1, 0), Cell(0, 0), Cell(0, 1), Cell(1, 1))
                        }
                    },
                    new LevelData
                    {
                        id = "level_07",
                        title = "Twin Ridges",
                        hint = "The top ridge opens the middle, then the center opens the far side.",
                        width = 8,
                        height = 8,
                        optimalSteps = 6,
                        units = new[]
                        {
                            Unit("A", "#E67E22", "right", Cell(6, 7), Cell(5, 7), Cell(4, 7), Cell(4, 6)),
                            Unit("B", "#16A085", "up", Cell(4, 5), Cell(4, 4), Cell(3, 4), Cell(3, 3)),
                            Unit("C", "#9B59B6", "left", Cell(7, 4), Cell(7, 5), Cell(6, 5), Cell(6, 6)),
                            Unit("D", "#F1C40F", "down", Cell(5, 2), Cell(5, 3), Cell(6, 3), Cell(6, 4)),
                            Unit("E", "#3498DB", "right", Cell(1, 1), Cell(0, 1), Cell(0, 0), Cell(1, 0)),
                            Unit("F", "#2ECC71", "up", Cell(2, 6), Cell(2, 5), Cell(1, 5), Cell(1, 4))
                        }
                    },
                    new LevelData
                    {
                        id = "level_08",
                        title = "Deep Corridor",
                        hint = "Longer chains mean more delayed openings. Watch the lower left lane.",
                        width = 9,
                        height = 8,
                        optimalSteps = 7,
                        units = new[]
                        {
                            Unit("A", "#E74C3C", "right", Cell(7, 7), Cell(6, 7), Cell(5, 7), Cell(5, 6), Cell(4, 6)),
                            Unit("B", "#27AE60", "up", Cell(5, 5), Cell(5, 4), Cell(4, 4), Cell(4, 3), Cell(3, 3)),
                            Unit("C", "#8E44AD", "left", Cell(8, 4), Cell(8, 5), Cell(7, 5), Cell(7, 6), Cell(6, 6)),
                            Unit("D", "#F39C12", "down", Cell(6, 1), Cell(6, 2), Cell(7, 2), Cell(7, 3), Cell(8, 3)),
                            Unit("E", "#3498DB", "right", Cell(2, 2), Cell(1, 2), Cell(1, 1), Cell(0, 1), Cell(0, 0)),
                            Unit("F", "#1ABC9C", "up", Cell(2, 6), Cell(2, 5), Cell(1, 5), Cell(1, 4), Cell(0, 4)),
                            Unit("G", "#D35400", "left", Cell(4, 0), Cell(5, 0), Cell(5, 1), Cell(4, 1))
                        }
                    },
                    new LevelData
                    {
                        id = "level_09",
                        title = "Wide Pressure",
                        hint = "A wide board gives you room to misread. Follow the top release first.",
                        width = 10,
                        height = 8,
                        optimalSteps = 7,
                        units = new[]
                        {
                            Unit("A", "#E74C3C", "right", Cell(8, 7), Cell(7, 7), Cell(6, 7), Cell(6, 6), Cell(5, 6)),
                            Unit("B", "#27AE60", "up", Cell(6, 5), Cell(6, 4), Cell(5, 4), Cell(5, 3), Cell(4, 3)),
                            Unit("C", "#8E44AD", "left", Cell(9, 4), Cell(9, 5), Cell(8, 5), Cell(8, 6), Cell(7, 6)),
                            Unit("D", "#F39C12", "down", Cell(7, 1), Cell(7, 2), Cell(8, 2), Cell(8, 3), Cell(9, 3)),
                            Unit("E", "#3498DB", "right", Cell(2, 1), Cell(1, 1), Cell(1, 0), Cell(0, 0), Cell(0, 1)),
                            Unit("F", "#1ABC9C", "up", Cell(3, 6), Cell(3, 5), Cell(2, 5), Cell(2, 4), Cell(1, 4)),
                            Unit("G", "#D35400", "left", Cell(5, 2), Cell(6, 2), Cell(6, 1), Cell(5, 1), Cell(5, 0))
                        }
                    },
                    new LevelData
                    {
                        id = "level_10",
                        title = "Grand Weave",
                        hint = "The last set mixes long hooks in every direction. Read top, then center, then bottom.",
                        width = 10,
                        height = 9,
                        optimalSteps = 8,
                        units = new[]
                        {
                            Unit("A", "#E74C3C", "right", Cell(8, 8), Cell(7, 8), Cell(6, 8), Cell(6, 7), Cell(5, 7)),
                            Unit("B", "#27AE60", "up", Cell(6, 6), Cell(6, 5), Cell(5, 5), Cell(5, 4), Cell(4, 4)),
                            Unit("C", "#8E44AD", "left", Cell(9, 5), Cell(9, 6), Cell(8, 6), Cell(8, 7), Cell(7, 7)),
                            Unit("D", "#F39C12", "down", Cell(7, 1), Cell(7, 2), Cell(8, 2), Cell(8, 3), Cell(9, 3)),
                            Unit("E", "#3498DB", "right", Cell(2, 2), Cell(1, 2), Cell(1, 1), Cell(0, 1), Cell(0, 0)),
                            Unit("F", "#1ABC9C", "up", Cell(3, 7), Cell(3, 6), Cell(2, 6), Cell(2, 5), Cell(1, 5)),
                            Unit("G", "#D35400", "left", Cell(5, 3), Cell(6, 3), Cell(6, 2), Cell(5, 2), Cell(5, 1)),
                            Unit("H", "#F1C40F", "down", Cell(4, 1), Cell(4, 2), Cell(3, 2), Cell(3, 3), Cell(2, 3))
                        }
                    }
                }
            };
        }

        private static ArrowUnitData Unit(string id, string color, string direction, GridCellData head, params GridCellData[] tail)
        {
            return new ArrowUnitData
            {
                id = id,
                color = color,
                direction = direction,
                head = head,
                tail = tail
            };
        }

        private static GridCellData Cell(int x, int y)
        {
            return new GridCellData
            {
                x = x,
                y = y
            };
        }
    }
}
