using SkiaSharp;

namespace Crosswords;

enum Direction
{
    Left, Right, Up, Down, LeftDown, DownLeft, RightDown, UpRight, DownRight
}

 class GridImage
{
    public static void Launch()
    {
         List<(int, int)> blocked1 = [(2, 1), (2, 3), (6, 7), (8, 7), (8, 9)];

        List<(int, int, string, Direction, bool)> def1 =
        [
            (0, 1, "Dé en pyramide", Direction.LeftDown, false),
            (0, 3, "Aztèques", Direction.RightDown, false),
            (0, 5, "Plus d'actions ?", Direction.RightDown, true),
            (0, 7, "Peut être icosa-édrique", Direction.Right, false),
            (1, 8, "Green-washing", Direction.Left, false),
            (2, 5, "Guerre au Fidji", Direction.Right, false),
            (3, 8, "Inattendu au DDOR", Direction.Left, false),
            (3, 8, "Puissance 4 qui bouge", Direction.Down, false),
            (4, 1, "Cerf-volant", Direction.Down, false),
            (4, 3, "Vegas", Direction.Down, false),
            (4, 5, "Pirate", Direction.Right, false),
            (5, 0, "Très vieux", Direction.Down, false),
            (5, 2, "Noir", Direction.Up, true),
            (5, 4, "Internet", Direction.Right, false),
            (6, 5, "Crète", Direction.Left, true),
            (6, 9, "Economie", Direction.Up, false),
            (7, 2, "Ça", Direction.Left, false),
            (7, 4, "Image", Direction.Right, false),
            (8, 5, "Planète naine", Direction.Left, true),
            (9, 2, "1 ou 11 ?", Direction.Left, false),
            (9, 4, "Fantasy Coop", Direction.Right, false),
        ];

        GenerateFile(def1, blocked1);

        List<(int, int)> blocked2 = [(2, 1), (2, 3), (2, 5), (2, 7), (2, 9), (6, 4), (6, 6), (6, 8), (8, 2), (8, 4)];
        List<(int, int, string, Direction, bool)> def2 =
        [
            (0, 1, "Végétalisation", Direction.LeftDown, true),
            (0, 3, "Meilleur guilde", Direction.RightDown, false),
            (0, 5, "Go + Dé + Inde", Direction.RightDown, false),
            (0, 7, "Scrabble + Jenga", Direction.RightDown, false),
            (0, 9, "Sous une Pluie d'Applaudis- sement", Direction.DownLeft, false),
            (2, 9, "Mère nourricière", Direction.DownLeft, true),
            (3, 0, "Dans sa manche", Direction.Down, false),
            (4, 1, "Place du dialogue", Direction.Down, false),
            (4, 3, "Tour coloré", Direction.Down, false),
            (4, 5, "Route de la soie", Direction.Down, true),
            (4, 7, "Au Soleil", Direction.Down, false),
            (4, 9, "Utile dans une Whodunit", Direction.Down, false),
            (6, 0, "Bateau célébre", Direction.UpRight, true),
            (6, 2, "Dungeon of Doom", Direction.Up, false),
            (7, 7, "Ancienne capitale", Direction.Left, true),
            (8, 6, "Multiple faces", Direction.RightDown, false),
            (8, 8, "Humain", Direction.UpRight, false),
            (9, 5, "Agence Spatiale", Direction.Right, true),
            (8, 0, "Negoce", Direction.DownRight, false),
        ];

        GenerateFile(def2, blocked2);

        List<(int, int)> blocked3 = [(2, 1), (2, 3), (2, 5), (2, 7), (4, 3), (6, 1), (8, 1)];
        List<(int, int, string, Direction, bool)> def3 =
        [
            (0, 1, "Steampunk", Direction.RightDown, false),
            (0, 3, "de la Liberté", Direction.RightDown, false),
            (0, 5, "Couleur secrète", Direction.RightDown, false),
            (0, 7, "Oiseaux tropicaux", Direction.RightDown, false),
            (0, 9, "Orient-Express", Direction.DownLeft, true),
            (2, 9, "Mer sans eaux", Direction.DownLeft, true),
            (3, 0, "Beaucoup de fanmade", Direction.Up, true),
            (4, 1, "Localisé sous Blitz", Direction.LeftDown, false),
            (4, 7, "Foot + Volley", Direction.Down, false),
            (4, 9, "Série TV à Taiwan", Direction.Down, false),
            (4, 5, "Pomme", Direction.DownLeft, true),
            (5, 6, "Alien", Direction.DownRight, true),
            (6, 5, "Grosses antennes radio", Direction.RightDown, true),
            (5, 8, "Route de Copenhague", Direction.Down, false),
            (7, 4, "Drapeau original", Direction.Right, false),
            (6, 3, "Mur à construire", Direction.DownLeft, true),
            (8, 3, "Tête de faucon", Direction.RightDown, false),
            (8, 5, "En noir à Londres", Direction.Right, false),
            (9, 9, "Route de Grenade", Direction.Left, true),
            (9, 2, "Maverick", Direction.Left, false),
        ];
        GenerateFile(def3, blocked3);

        List<(int, int)> blocked4 = [(0, 2), (0, 4), (2, 4), (2, 2), (2, 6), (2, 8), (4, 6), (4, 8), (6, 8)];
        List<(int, int, string, Direction, bool)> def4 =
        [
            (0, 0, "Peuples spatiaux (FR)", Direction.DownRight, true),
            (0, 6, "Ferme au Ghana", Direction.LeftDown, false),
            (0, 8, "Niña, Pinta y ?", Direction.LeftDown, true),
            (2, 0, "Super diamant", Direction.DownRight, true),
            (4, 0, "Horloge", Direction.Down, true),
            (4, 2, "Tigre à dent de sabre", Direction.Down, false),
            (4, 4, "Clan Japonais", Direction.Down, false),
            (5, 1, "The Contest", Direction.Up, false),
            (5, 3, "Musique à thème", Direction.Up, false),
            (5, 5, "Pollution de l'air", Direction.Right, false),
            (6, 6, "Colosse", Direction.Left, false),
            (7, 3, "Ça ressemble à Mad Max", Direction.Right, false),
            (7, 9, "Gestion de l'eau", Direction.Up, true),
            (8, 6, "Voyage en Chine", Direction.Left, true),
            (8, 8, "Symbole de l'arsenic", Direction.RightDown, false),
            (9, 3, "D.O.M.E", Direction.Right, true),
            (9, 3, "Perroquet chez HABA", Direction.Left, false),
            (7, 1, "Mésopotamie", Direction.Down, false),
        ];
        GenerateFile(def4, blocked4);
    }

    private static int _gen;

    private static void GenerateFile(List<(int, int, string, Direction, bool)> def, List<(int, int)> blocked)
    {
// Create a 10x10 grid with black border
        const int gridSize = 10;
        const int borderWidth = 2;

// Calculate total image size including border
        const int imageSize = 750;
        const int cellSize = imageSize / gridSize;

// Create white bitmap
        using SKBitmap bitmap = new SKBitmap(imageSize, imageSize);
        using (SKCanvas canvas = new SKCanvas(bitmap))
        {
            // Fill with white background
            canvas.Clear(SKColors.White);

            // Draw grid lines
            using (SKPaint gridPaint = new SKPaint())
            {
                gridPaint.Color = SKColors.Black;
                gridPaint.StrokeWidth = 1;
                for (int i = 1; i <= gridSize; i++)
                {
                    // Vertical lines - start and end inside the border
                    float x = borderWidth + i * cellSize;
                    canvas.DrawLine(x, borderWidth, x, imageSize - borderWidth, gridPaint);

                    // Horizontal lines - start and end inside the border
                    float y = borderWidth + i * cellSize;
                    canvas.DrawLine(borderWidth, y, imageSize - borderWidth, y, gridPaint);
                }
            }

            // Draw blocked cells as black
            using (SKPaint blockedPaint = new SKPaint())
            {
                blockedPaint.Color = SKColors.LightSlateGray;

                foreach ((int row, int col) in blocked)
                {
                    float cellX = (borderWidth + col * cellSize) + 1;
                    float cellY = (borderWidth + row * cellSize) + 1;
                    canvas.DrawRect(cellX, cellY, cellSize - 1, cellSize - 1, blockedPaint);
                }
            }

            // Draw text from def list
            using (SKPaint textPaint = new SKPaint())
            {
                textPaint.Color = SKColors.Black;
                textPaint.IsAntialias = true;
                textPaint.TextEncoding = SKTextEncoding.Utf8;

                // Group def entries by cell position
                Dictionary<(int, int), List<(string, Direction, bool)>> cellGroups = def.GroupBy(item => (item.Item1, item.Item2))
                    .ToDictionary(g => g.Key, g => g.Select(item => (item.Item3, item.Item4, item.Item5)).ToList());

                foreach (KeyValuePair<(int, int), List<(string, Direction, bool)>> cellGroup in cellGroups)
                {
                    (int row, int col) = cellGroup.Key;
                    List<(string, Direction, bool)> texts = cellGroup.Value;

                    // Check if any item in this cell is a diamond
                    bool hasDiamond = texts.Any(t => t.Item3);

                    // Draw yellow background for diamond cells
                    if (hasDiamond)
                    {
                        using SKPaint diamondPaint = new SKPaint();
                        diamondPaint.Color = new SKColor(255, 225, 20, 255); // Light yellow
                        float cellX = borderWidth + col * cellSize;
                        float cellY = borderWidth + row * cellSize;
                        canvas.DrawRect(cellX + 1, cellY + 1, cellSize - 2, cellSize - 2, diamondPaint);
                    }

                    float x = borderWidth + col * cellSize + cellSize / 2f;
                    float y = borderWidth + row * cellSize + cellSize / 2f;

                    // Create all lines from all texts in this cell
                    List<string> allLines = [];
                    List<List<string>> textGroups = []; // Groups of lines per definition
                    List<Direction> definitionDirections = []; // Direction per definition

                    for (int i = 0; i < texts.Count; i++)
                    {
                        (string text, Direction direction, _) = texts[i];
                        List<string> textLines = SplitTextIntoLines(text, cellSize - 4, textPaint);
                        allLines.AddRange(textLines);
                        textGroups.Add(textLines);
                        definitionDirections.Add(direction);

                        // Add separator line between different texts (but not after last one)
                        if (i < texts.Count - 1)
                        {
                            allLines.Add("SEPARATOR");
                            textGroups.Add(["SEPARATOR"]);
                            definitionDirections.Add(Direction.Down); // Default for separator
                        }
                    }

                    // Find optimal text size to fit all lines in cell
                    float defaultTextSize = 12f; // Default text size
                    float minTextSize = 4f; // Minimum readable size
                    float textSize = defaultTextSize;

                    SKRect textBounds = new SKRect();

                    // Binary search for best fitting text size
                    while (textSize > minTextSize)
                    {
                        textPaint.TextSize = textSize;

                        // Calculate total height needed for all lines
                        float totalHeight = 0;
                        float maxWidth = 0;
                        foreach (string line in allLines)
                        {
                            textPaint.MeasureText(line, ref textBounds);
                            totalHeight += textBounds.Height;
                            maxWidth = Math.Max(maxWidth, textBounds.Width);
                        }

                        // Add spacing between lines
                        if (allLines.Count > 1)
                            totalHeight += (allLines.Count - 1) * 2;

                        // Check if all lines fit in cell with padding
                        if (maxWidth <= cellSize - 4 && totalHeight <= cellSize - 4)
                        {
                            break; // Found fitting size
                        }

                        textSize -= 0.5f; // Reduce size and try again
                    }

                    // Ensure minimum size
                    if (textSize < minTextSize)
                        textSize = minTextSize;

                    textPaint.TextSize = textSize;

                    // Draw each line centered
                    float lineHeight = 0;
                    foreach (string line in allLines)
                    {
                        textPaint.MeasureText(line, ref textBounds);
                        lineHeight = textBounds.Height;
                    }

                    float totalTextHeight = allLines.Count * lineHeight + (allLines.Count - 1) * 2;

                    float extraTopPadding = (row == 3 && col == 8) ? 4f : 0f;
                    float startY = y - totalTextHeight / 2f + lineHeight / 2f + extraTopPadding;

                    int currentLineIndex = 0;
                    for (int groupIndex = 0; groupIndex < textGroups.Count; groupIndex++)
                    {
                        List<string> linesInGroup = textGroups[groupIndex];
                        Direction direction = definitionDirections[groupIndex];

                        // Draw all lines in this group
                        for (int lineIndex = 0; lineIndex < linesInGroup.Count; lineIndex++)
                        {
                            string line = linesInGroup[lineIndex];

                            // Check if this is a separator line
                            if (line == "SEPARATOR")
                            {
                                // Draw horizontal line separator
                                using (SKPaint linePaint = new SKPaint())
                                {
                                    linePaint.Color = SKColors.Black;
                                    linePaint.StrokeWidth = 1;
                                    float lineSpacing = (row == 3 && col == 8) ? 1 : 2;
                                    float lineY = startY + currentLineIndex * (lineHeight + lineSpacing);
                                    canvas.DrawLine(x - cellSize / 2, lineY, x + cellSize / 2, lineY, linePaint);
                                }
                            }
                            else
                            {
                                textPaint.Color = SKColors.Black;
                                textPaint.TextSize = textSize;
                                textPaint.MeasureText(line, ref textBounds);

                                float textX = x - textBounds.Width / 2f - textBounds.Left;
                                float textY = startY + currentLineIndex * (lineHeight + 2);

                                canvas.DrawText(line, textX, textY, textPaint);

                                // Draw arrow for first line of each definition
                                if (lineIndex == 0)
                                {
                                    DrawArrow(canvas, x, y, direction);
                                }
                            }

                            currentLineIndex++;
                        }
                    }
                }
            }
            
            // Draw thicker borders for cells with def entries
            List<(int, int)> defCells = def.Select(item => (item.Item1, item.Item2)).Distinct().ToList();
            using (SKPaint defBorderPaint = new SKPaint())
            {
                defBorderPaint.Color = SKColors.Black;
                defBorderPaint.StrokeWidth = 3;

                foreach ((int row, int col) in defCells)
                {
                    float cellX = borderWidth + col * cellSize;
                    float cellY = borderWidth + row * cellSize;

                    // Draw individual lines around the cell perimeter
                    canvas.DrawLine(cellX, cellY, cellX + cellSize, cellY, defBorderPaint); // Top
                    canvas.DrawLine(cellX, cellY + cellSize, cellX + cellSize, cellY + cellSize, defBorderPaint); // Bottom
                    canvas.DrawLine(cellX, cellY, cellX, cellY + cellSize, defBorderPaint); // Left
                    canvas.DrawLine(cellX + cellSize, cellY, cellX + cellSize, cellY + cellSize, defBorderPaint); // Right
                }
            }
            
            // Draw black border using filled rectangles (non-overlapping)
            using (SKPaint borderPaint = new SKPaint())
            {
                borderPaint.Color = SKColors.Black;
                borderPaint.StrokeWidth = 2;
                borderPaint.Style = SKPaintStyle.Stroke;
                canvas.DrawRect(1, 1, imageSize - 2, imageSize - 2, borderPaint);
            }
        }

// Save the image
        using (SKImage image = SKImage.FromBitmap(bitmap))
        using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
        using (FileStream stream = File.OpenWrite($"grid_10x10_{++_gen}.png"))
        {
            data.SaveTo(stream);
        }

        Console.WriteLine("10x10 grid image created as 'grid_10x10.png'");
    }


    static List<string> SplitTextIntoLines(string text, float maxWidth, SKPaint paint)
    {
        string[] words = text.Split(' ', '-');
        List<string> lines = [];
        string currentLine = "";

        foreach (string word in words)
        {
            string testLine = string.IsNullOrEmpty(currentLine) ? word : currentLine + " " + word;
            SKRect bounds = new SKRect();
            paint.MeasureText(testLine, ref bounds);

            if (bounds.Width <= maxWidth)
            {
                currentLine = testLine;
            }
            else
            {
                if (!string.IsNullOrEmpty(currentLine))
                {
                    lines.Add(currentLine);
                    currentLine = word;
                }
                else
                {
                    // Word is too long, split it
                    lines.Add(word);
                    currentLine = "";
                }
            }
        }

        if (!string.IsNullOrEmpty(currentLine))
        {
            lines.Add(currentLine);
        }

        return lines;
    }

    static void DrawArrow(SKCanvas canvas, float centerX, float centerY, Direction direction)
    {
        using (SKPaint arrowPaint = new SKPaint())
        {
            arrowPaint.Color = SKColors.Black;
            arrowPaint.StrokeWidth = 2;
            arrowPaint.IsAntialias = true;

            const float arrowSize = 10f;
            const float arrowLength = 18f;
            const float cellRadius = 37.5f; // Half of cell size (75/2)

            switch (direction)
            {
                case Direction.Up:
                    canvas.DrawLine(centerX, centerY - cellRadius, centerX, centerY - cellRadius - arrowLength, arrowPaint);
                    canvas.DrawLine(centerX, centerY - cellRadius - arrowLength, centerX - arrowSize / 2, centerY - cellRadius - arrowLength + arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX, centerY - cellRadius - arrowLength, centerX + arrowSize / 2, centerY - cellRadius - arrowLength + arrowSize / 2, arrowPaint);
                    break;

                case Direction.Down:
                    canvas.DrawLine(centerX, centerY + cellRadius, centerX, centerY + cellRadius + arrowLength, arrowPaint);
                    canvas.DrawLine(centerX, centerY + cellRadius + arrowLength, centerX - arrowSize / 2, centerY + cellRadius + arrowLength - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX, centerY + cellRadius + arrowLength, centerX + arrowSize / 2, centerY + cellRadius + arrowLength - arrowSize / 2, arrowPaint);
                    break;

                case Direction.Left:
                    canvas.DrawLine(centerX - cellRadius, centerY, centerX - cellRadius - arrowLength, centerY, arrowPaint);
                    canvas.DrawLine(centerX - cellRadius - arrowLength, centerY, centerX - cellRadius - arrowLength + arrowSize / 2, centerY - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX - cellRadius - arrowLength, centerY, centerX - cellRadius - arrowLength + arrowSize / 2, centerY + arrowSize / 2, arrowPaint);
                    break;

                case Direction.Right:
                    canvas.DrawLine(centerX + cellRadius, centerY, centerX + cellRadius + arrowLength, centerY, arrowPaint);
                    canvas.DrawLine(centerX + cellRadius + arrowLength, centerY, centerX + cellRadius + arrowLength - arrowSize / 2, centerY - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX + cellRadius + arrowLength, centerY, centerX + cellRadius + arrowLength - arrowSize / 2, centerY + arrowSize / 2, arrowPaint);
                    break;

                case Direction.LeftDown:
                    // Single L-shaped arrow starting from left border with 90° angle, staying in one cell
                    canvas.DrawLine(centerX - cellRadius, centerY, centerX - cellRadius - arrowSize, centerY, arrowPaint);
                    canvas.DrawLine(centerX - cellRadius - arrowSize, centerY, centerX - cellRadius - arrowSize, centerY + arrowSize, arrowPaint);
                    // Arrowhead pointing down at the end
                    canvas.DrawLine(centerX - cellRadius - arrowSize, centerY + arrowSize, centerX - cellRadius - arrowSize - arrowSize / 2, centerY + arrowSize - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX - cellRadius - arrowSize, centerY + arrowSize, centerX - cellRadius - arrowSize + arrowSize / 2, centerY + arrowSize - arrowSize / 2, arrowPaint);
                    break;

                case Direction.RightDown:
                    // Single L-shaped arrow starting from right border with 90° angle, staying in one cell
                    canvas.DrawLine(centerX + cellRadius, centerY, centerX + cellRadius + arrowSize, centerY, arrowPaint);
                    canvas.DrawLine(centerX + cellRadius + arrowSize, centerY, centerX + cellRadius + arrowSize, centerY + arrowSize, arrowPaint);
                    // Arrowhead pointing down at the end
                    canvas.DrawLine(centerX + cellRadius + arrowSize, centerY + arrowSize, centerX + cellRadius + arrowSize - arrowSize / 2, centerY + arrowSize - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX + cellRadius + arrowSize, centerY + arrowSize, centerX + cellRadius + arrowSize + arrowSize / 2, centerY + arrowSize - arrowSize / 2, arrowPaint);
                    break;

                case Direction.DownLeft:
                    // Single L-shaped arrow starting from bottom border with 90° angle, staying in one cell
                    canvas.DrawLine(centerX, centerY + cellRadius, centerX, centerY + cellRadius + arrowSize, arrowPaint);
                    canvas.DrawLine(centerX, centerY + cellRadius + arrowSize, centerX - arrowSize, centerY + cellRadius + arrowSize, arrowPaint);
                    // Arrowhead pointing left at the end
                    canvas.DrawLine(centerX - arrowSize, centerY + cellRadius + arrowSize, centerX - arrowSize + arrowSize / 2, centerY + cellRadius + arrowSize - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX - arrowSize, centerY + cellRadius + arrowSize, centerX - arrowSize + arrowSize / 2, centerY + cellRadius + arrowSize + arrowSize / 2, arrowPaint);
                    break;

                case Direction.DownRight:
                    // Single L-shaped arrow starting from bottom border with 90° angle, staying in one cell
                    canvas.DrawLine(centerX, centerY + cellRadius, centerX, centerY + cellRadius + arrowSize, arrowPaint);
                    canvas.DrawLine(centerX, centerY + cellRadius + arrowSize, centerX + arrowSize, centerY + cellRadius + arrowSize, arrowPaint);
                    // Arrowhead pointing right at the end
                    canvas.DrawLine(centerX + arrowSize, centerY + cellRadius + arrowSize, centerX + arrowSize - arrowSize / 2, centerY + cellRadius + arrowSize - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX + arrowSize, centerY + cellRadius + arrowSize, centerX + arrowSize - arrowSize / 2, centerY + cellRadius + arrowSize + arrowSize / 2, arrowPaint);
                    break;

                case Direction.UpRight:
                    // Single L-shaped arrow starting from top border with 90° angle, staying in one cell
                    canvas.DrawLine(centerX, centerY - cellRadius, centerX, centerY - cellRadius - arrowSize, arrowPaint);
                    canvas.DrawLine(centerX, centerY - cellRadius - arrowSize, centerX + arrowSize, centerY - cellRadius - arrowSize, arrowPaint);
                    // Arrowhead pointing right at the end
                    canvas.DrawLine(centerX + arrowSize, centerY - cellRadius - arrowSize, centerX + arrowSize - arrowSize / 2, centerY - cellRadius - arrowSize - arrowSize / 2, arrowPaint);
                    canvas.DrawLine(centerX + arrowSize, centerY - cellRadius - arrowSize, centerX + arrowSize - arrowSize / 2, centerY - cellRadius - arrowSize + arrowSize / 2, arrowPaint);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
            }
        }
    }
}