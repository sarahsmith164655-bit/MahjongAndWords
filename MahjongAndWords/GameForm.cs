using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MahjongAndWords
{
    public partial class GameForm: Form
    {
        private const int TILE_WIDTH = 70;
        private const int TILE_HEIGHT = 90;
        private const int TILE_THICKNESS = 12;
        private const int GRID_ROWS = 8;
        private const int GRID_COLS = 12;
        private const int MAX_LEVEL = 9;
        private const int MAX_LAYERS = 3;

        private Tile[,,] board = new Tile[GRID_ROWS, GRID_COLS, MAX_LAYERS];
        private Tile firstSelectedTile = null;
        private Tile secondSelectedTile = null;
        private int matchesRemaining = 0;
        private int currentLevel = 1;
        private int basePairs = 8;
        private int pairsIncrement = 4;
        private Random random = new Random();
        private Timer selectionTimer;
        private Timer hintTimer;
        private int score = 0;
        private int hintsUsed = 0;
        private int hintsAvailable = 3;
        private bool isShowingHint = false;
        private List<Tile> hintTiles = new List<Tile>();

        // Словарь слов для игры (будет загружен из файла)
        private Dictionary<string, string[]> wordDictionary = new Dictionary<string, string[]>();

        // Слова для текущего уровня
        private List<string[]> currentLevelWords = new List<string[]>();
        public GameForm()
        {
            InitializeComponent();
            LoadWordDictionary();
            SetupTimers();
            InitializeGame();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }

        private void LoadWordDictionary()
        {
            try
            {
                if (File.Exists(@"C:\Users\admin\Desktop\Курсовая\dictionary.txt"))
                {
                    string[] allWords = File.ReadAllLines(@"C:\Users\admin\Desktop\Курсовая\dictionary.txt");

                    wordDictionary.Clear();

                    foreach (string word in allWords)
                    {
                        string cleanWord = word.Trim().ToUpper();

                        if (string.IsNullOrEmpty(cleanWord) || cleanWord.Length < 3)
                            continue;

                        List<string[]> possibleSplits = GenerateWordSplits(cleanWord);

                        if (possibleSplits.Count > 0)
                        {
                            string[] bestSplit = possibleSplits
                                .OrderByDescending(split => Math.Min(split[0].Length, split[1].Length))
                                .First();

                            wordDictionary[cleanWord] = bestSplit;
                        }
                    }

                    if (wordDictionary.Count < 10)
                    {
                        MessageBox.Show($"Загружено слишком мало слов: {wordDictionary.Count}. " +
                                      "Убедитесь, что файл dictionary.txt содержит достаточно слов.",
                                      "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //BackUpWords();
                    }
                    else
                    {
                        MessageBox.Show($"Словарь загружен успешно! Слов: {wordDictionary.Count}",
                                      "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Файл dictionary.txt не найден! Будет использован встроенный словарь.",
                                  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //BackUpWords();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке словаря: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //BackUpWords();
            }
        }

        private List<string[]> GenerateWordSplits(string word)
        {
            List<string[]> splits = new List<string[]>();

            int splitPoint = word.Length / 2;
            for (int i = -1; i <= 1; i++)
            {
                int currentSplit = splitPoint + i;
                if (currentSplit >= 2 && currentSplit <= word.Length - 2)
                {
                    splits.Add(new string[] {
                            word.Substring(0, currentSplit),
                            word.Substring(currentSplit)
                        });
                }
            }
            
            return splits;
        }

        //private void BackUpWords()
        //{
        //    wordDictionary = new Dictionary<string, string[]>
        //    {
        //        {"КОМПЬЮТЕР", new string[] {"КОМ", "ПЬЮТЕР"}},
        //        {"ТЕЛЕФОН", new string[] {"ТЕ", "ЛЕФОН"}},
        //        {"МОНИТОР", new string[] {"МО", "НИТОР"}},
        //        {"КЛАВИАТУРА", new string[] {"КЛА", "ВИАТУРА"}},
        //        {"ПРОГРАММА", new string[] {"ПРО", "ГРАММА"}},
        //        {"ИНТЕРНЕТ", new string[] {"ИН", "ТЕРНЕТ"}},
        //        {"СОБАКА", new string[] {"СО", "БАКА"}},
        //        {"КОШКА", new string[] {"КО", "ШКА"}},
        //        {"СТОЛ", new string[] {"С", "ТОЛ"}},
        //        {"СТУЛ", new string[] {"С", "ТУЛ"}},
        //        {"ОКНО", new string[] {"О", "КНО"}},
        //        {"ДВЕРЬ", new string[] {"Д", "ВЕРЬ"}},
        //        {"КНИГА", new string[] {"К", "НИГА"}},
        //        {"РУЧКА", new string[] {"РУ", "ЧКА"}},
        //        {"БУМАГА", new string[] {"БУ", "МАГА"}}
        //    };
        //}

        private void InitializeGame()
        {
            LoadWordsForLevel();
            CreateBoard();
            CalculateActiveTiles();
            this.Paint += new PaintEventHandler(DrawBoard);
            this.MouseClick += new MouseEventHandler(HandleTile_Click);
            this.DoubleBuffered = true;
            this.ClientSize = new Size(
                GRID_COLS * TILE_WIDTH + 40,
                GRID_ROWS * TILE_HEIGHT + 140);

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            if (bnt_Hint != null)
            {
                bnt_Hint.Text = $"Подсказка ({hintsAvailable})";
                bnt_Hint.Enabled = hintsAvailable > 0 && !isShowingHint;
                bnt_Hint.BackColor = hintsAvailable > 0 ? Color.LightBlue : Color.LightGray;
            }
        }

        private void ShuffleRemainingTiles()
        {
            // Собираем все оставшиеся плитки
            List<Tile> remainingTiles = new List<Tile>();
            List<TileWordData> remainingWordParts = new List<TileWordData>();

            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null)
                        {
                            remainingTiles.Add(tile);
                            remainingWordParts.Add(new TileWordData(
                                tile.FullWord,
                                tile.Text,
                                tile.IsFirstPart));
                        }
                    }
                }
            }

            // Перемешиваем части слов
            ShuffleList(remainingWordParts);

            // Очищаем доску
            ClearBoard();

            // Создаем список всех позиций
            List<TilePosition> allPositions = new List<TilePosition>();
            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        allPositions.Add(new TilePosition(col, row, layer));
                    }
                }
            }

            // Перемешиваем позиции
            ShuffleList(allPositions);

            // Размещаем плитки в случайном порядке
            for (int i = 0; i < Math.Min(remainingWordParts.Count, allPositions.Count); i++)
            {
                var pos = allPositions[i];
                var wordPart = remainingWordParts[i];

                Tile tile = new Tile(
                    Color.Olive,
                    new Point(pos.X, pos.Y),
                    pos.Layer,
                    wordPart.Text,
                    wordPart.IsFirstPart,
                    wordPart.FullWord);

                board[pos.Y, pos.X, pos.Layer] = tile;
            }

            // Пересчитываем активные плитки
            CalculateActiveTiles();

            // Проверяем, есть ли возможные ходы
            if (!HasValidMoves())
            {
                // Если после перемешивания все равно нет ходов, перемешиваем еще раз
                MessageBox.Show("После перемешивания все равно нет возможных ходов. Перемешиваю еще раз...",
                              "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShuffleRemainingTiles();
                return;
            }

            MessageBox.Show("Плитки перемешаны!", "Перемешивание",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Invalidate();
            UpdateButtons();
        }

        private void Btn_Hint_Click(object sender, EventArgs e)
        {
            if (hintsAvailable > 0 && !isShowingHint)
            {
                ShowHint();
                hintsUsed++;
                hintsAvailable--;
                UpdateButtons();
            }
            else if (hintsAvailable == 0)
            {
                MessageBox.Show("Подсказки закончились!\nЗакончите уровень, чтобы получить новые.",
                    "Нет подсказок", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowHint()
        {
            hintTiles.Clear();
            isShowingHint = true;

            Dictionary<string, List<Tile>> activeTilesByWord = new Dictionary<string, List<Tile>>();

            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null && tile.IsActive)
                        {
                            if (!activeTilesByWord.ContainsKey(tile.FullWord))
                                activeTilesByWord[tile.FullWord] = new List<Tile>();
                            activeTilesByWord[tile.FullWord].Add(tile);
                        }
                    }
                }
            }

            foreach (var wordGroup in activeTilesByWord)
            {
                if (wordGroup.Value.Count >= 2)
                {
                    Tile firstPart = wordGroup.Value.FirstOrDefault(t => t.IsFirstPart);
                    Tile secondPart = wordGroup.Value.FirstOrDefault(t => !t.IsFirstPart);

                    if (firstPart != null && secondPart != null && firstPart != secondPart)
                    {
                        hintTiles.Add(firstPart);
                        hintTiles.Add(secondPart);
                        break;
                    }
                }
            }

            if (hintTiles.Count == 2)
            {
                foreach (var tile in hintTiles)
                {
                    tile.IsHinted = true;
                }

                if (hintTimer != null)
                {
                    hintTimer.Start();
                }

                this.Invalidate();
            }
            else
            {
                MessageBox.Show("Нет доступных ходов для подсказки. Попробуйте перемешать плитки.",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                isShowingHint = false;
                UpdateButtons();
            }
        }

        private void LoadWordsForLevel()
        {
            currentLevelWords.Clear();
            int wordsNeeded = basePairs + ((currentLevel - 1) * pairsIncrement);

            if (wordDictionary.Count < wordsNeeded)
            {
                MessageBox.Show($"В словаре недостаточно слов ({wordDictionary.Count}). " +
                              $"Нужно {wordsNeeded}. Увеличивается сложность медленнее.",
                              "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                wordsNeeded = wordDictionary.Count;
            }

            var availableWords = wordDictionary.ToList();
            ShuffleList(availableWords);

            for (int i = 0; i < Math.Min(wordsNeeded, availableWords.Count); i++)
            {
                string word = availableWords[i].Key;
                string[] parts = availableWords[i].Value;
                currentLevelWords.Add(new string[] { word, parts[0], parts[1] });
            }

            if (wordsNeeded > availableWords.Count)
            {
                int repeats = 0;
                while (currentLevelWords.Count < wordsNeeded)
                {
                    string[] wordData = currentLevelWords[repeats % currentLevelWords.Count];
                    currentLevelWords.Add(wordData);
                    repeats++;
                }
            }

            hintsAvailable = 3;
            //hintsUsed = 0;
            UpdateButtons();
        }

        private void SetupTimers()
        {
            selectionTimer = new Timer();
            selectionTimer.Interval = 800;
            selectionTimer.Tick += SelectionTimer_Tick;

            hintTimer = new Timer();
            hintTimer.Interval = 2000;
            hintTimer.Tick += HintTimer_Tick;
        }

        private void HintTimer_Tick(object sender, EventArgs e)
        {
            foreach (var tile in hintTiles)
            {
                if (tile != null)
                {
                    tile.IsHinted = false;
                }
            }
            hintTiles.Clear();
            isShowingHint = false;

            if (hintTimer != null)
            {
                hintTimer.Stop();
            }

            this.Invalidate();
            UpdateButtons();
        }

        private void CreateBoard()
        {
            int maxAttempts = 50;
            int attempt = 0;

            while (attempt < maxAttempts)
            {
                attempt++;
                ClearBoard();

                int pairsCount = currentLevelWords.Count;

                if (pairsCount <= 10)
                {
                    CreateCompactPattern(pairsCount);
                }
                else if (pairsCount <= 16)
                {
                    CreateMediumPattern(pairsCount);
                }
                else
                {
                    CreateWidePattern(pairsCount);
                }

                EnsureWordPairs();
                RecalculateMatchesRemaining();
                CalculateActiveTiles();

                if (VerifyAllCoveredTilesAreInactive() && HasValidMoves())
                {
                    return;
                }
            }

            GenerateGuaranteedBoard();
        }

        private void CreateCompactPattern(int pairsCount)
        {
            int centerX = GRID_COLS / 2;
            int centerY = GRID_ROWS / 2;

            List<TilePosition> positions = new List<TilePosition>();

            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int height = random.Next(1, 3);
                    for (int layer = 0; layer < height; layer++)
                    {
                        AddSymmetricalPositions(positions,
                            new Point(centerX + dx, centerY + dy),
                            centerX, centerY, layer);
                    }
                }
            }

            PlaceWordTilesFromPositions(positions, pairsCount);
        }

        private void CreateMediumPattern(int pairsCount)
        {
            int centerX = GRID_COLS / 2;
            int centerY = GRID_ROWS / 2;

            List<TilePosition> positions = new List<TilePosition>();

            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dy = -2; dy <= 2; dy++)
                {
                    if (Math.Abs(dx) + Math.Abs(dy) <= 3)
                    {
                        int height = random.Next(1, 3);
                        for (int layer = 0; layer < height; layer++)
                        {
                            AddSymmetricalPositions(positions,
                                new Point(centerX + dx, centerY + dy),
                                centerX, centerY, layer);
                        }
                    }
                }
            }

            PlaceWordTilesFromPositions(positions, pairsCount);
        }

        private void CreateWidePattern(int pairsCount)
        {
            int centerX = GRID_COLS / 2;
            int centerY = GRID_ROWS / 2;

            List<TilePosition> positions = new List<TilePosition>();

            for (int dx = -3; dx <= 3; dx++)
            {
                for (int dy = -2; dy <= 2; dy++)
                {
                    if (Math.Abs(dx) + Math.Abs(dy) <= 4)
                    {
                        int height = random.Next(1, 3);
                        for (int layer = 0; layer < height; layer++)
                        {
                            positions.Add(new TilePosition(centerX + dx, centerY + dy, layer));
                        }
                    }
                }
            }

            PlaceWordTilesFromPositions(positions, pairsCount);
        }

        private void PlaceWordTilesFromPositions(List<TilePosition> positions, int pairsCount)
        {
            var filteredPositions = new List<TilePosition>();
            var seenCells = new HashSet<(int X, int Y, int Layer)>();
            int collectedCount = 0;

            foreach (var p in positions)
            {
                // Проверка границ
                if (p.X >= 0 && p.X < GRID_COLS && p.Y >= 0 && p.Y < GRID_ROWS)
                {
                    // Проверка уникальности по X, Y и Layer
                    var cellKey = (p.X, p.Y, p.Layer);
                    if (!seenCells.Contains(cellKey))
                    {
                        seenCells.Add(cellKey);
                        filteredPositions.Add(p);
                        collectedCount++;

                        // Останавливаемся, когда собрали нужное количество
                        if (collectedCount >= pairsCount * 2)
                        {
                            break;
                        }
                    }
                }
            }

            positions = filteredPositions;
            List<string[]> shuffledWords = new List<string[]>(currentLevelWords);
            ShuffleList(shuffledWords);

            List<TileWordData> wordParts = new List<TileWordData>();
            foreach (var wordData in shuffledWords)
            {
                wordParts.Add(new TileWordData(wordData[0], wordData[1], true));
                wordParts.Add(new TileWordData(wordData[0], wordData[2], false));
            }
            ShuffleList(wordParts);

            int partIndex = 0;
            foreach (var pos in positions)
            {
                if (partIndex >= wordParts.Count) break;

                if (board[pos.Y, pos.X, pos.Layer] == null)
                {
                    Tile tile = new Tile(
                        Color.SandyBrown,
                        new Point(pos.X, pos.Y),
                        pos.Layer,
                        wordParts[partIndex].Text,
                        wordParts[partIndex].IsFirstPart,
                        wordParts[partIndex].FullWord);

                    board[pos.Y, pos.X, pos.Layer] = tile;
                    partIndex++;
                }
            }
        }

        private void AddSymmetricalPositions(List<TilePosition> positions, Point basePoint, int centerX, int centerY, int layer)
        {
            int dx = basePoint.X - centerX;
            int dy = basePoint.Y - centerY;

            positions.Add(new TilePosition(centerX + dx, centerY + dy, layer));
            positions.Add(new TilePosition(centerX - dx, centerY + dy, layer));
        }

        private void GenerateGuaranteedBoard()
        {
            ClearBoard();

            int pairsCount = currentLevelWords.Count;
            int centerX = GRID_COLS / 2;
            int centerY = GRID_ROWS / 2;

            List<Point> basePositions = new List<Point>();

            for (int dy = -2; dy <= 2; dy++)
            {
                for (int dx = -3; dx <= 3; dx++)
                {
                    if (Math.Abs(dx) + Math.Abs(dy) <= 4)
                    {
                        basePositions.Add(new Point(centerX + dx, centerY + dy));
                    }
                }
            }

            CreateColumns(basePositions, pairsCount);
            EnsureWordPairs();
            RecalculateMatchesRemaining();
            CalculateActiveTiles();
        }

        private void CreateColumns(List<Point> basePositions, int pairsCount)
        {
            List<TileWordData> wordParts = new List<TileWordData>();
            foreach (var wordData in currentLevelWords)
            {
                wordParts.Add(new TileWordData(wordData[0], wordData[1], true));
                wordParts.Add(new TileWordData(wordData[0], wordData[2], false));
            }
            ShuffleList(wordParts);

            int partIndex = 0;
            int totalPartsNeeded = pairsCount * 2;

            foreach (var pos in basePositions)
            {
                if (partIndex >= totalPartsNeeded) break;

                int height = random.Next(1, 3);

                for (int layer = 0; layer < height && partIndex < totalPartsNeeded; layer++)
                {
                    if (board[pos.Y, pos.X, layer] == null)
                    {
                        Tile tile = new Tile(
                            Color.SandyBrown,
                            pos,
                            layer,
                            wordParts[partIndex % wordParts.Count].Text,
                            wordParts[partIndex % wordParts.Count].IsFirstPart,
                            wordParts[partIndex % wordParts.Count].FullWord);

                        board[pos.Y, pos.X, layer] = tile;
                        partIndex++;
                    }
                }
            }
        }

        private void EnsureWordPairs()
        {
            Dictionary<string, List<Tile>> tilesByWord = new Dictionary<string, List<Tile>>();

            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null)
                        {
                            if (!tilesByWord.ContainsKey(tile.FullWord))
                                tilesByWord[tile.FullWord] = new List<Tile>();
                            tilesByWord[tile.FullWord].Add(tile);
                        }
                    }
                }
            }

            foreach (var pair in tilesByWord)
            {
                if (pair.Value.Count % 2 != 0)
                {
                    Tile tileToRemove = pair.Value.Last();
                    board[tileToRemove.Position.Y, tileToRemove.Position.X, tileToRemove.Layer] = null;
                }
            }
        }

        private bool VerifyAllCoveredTilesAreInactive()
        {
            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    bool foundTop = false;
                    for (int layer = MAX_LAYERS - 1; layer >= 0; layer--)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null)
                        {
                            if (!foundTop)
                            {
                                if (!tile.IsActive)
                                {
                                    return false;
                                }
                                foundTop = true;
                            }
                            else
                            {
                                if (tile.IsActive)
                                {
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        private void RecalculateMatchesRemaining()
        {
            int totalTiles = 0;
            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        if (board[row, col, layer] != null)
                            totalTiles++;
                    }
                }
            }

            matchesRemaining = totalTiles / 2;
        }

        private void ClearBoard()
        {
            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        board[row, col, layer] = null;
                    }
                }
            }
        }

        private void ShuffleList<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        private void CalculateActiveTiles()
        {
            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null)
                        {
                            tile.IsActive = false;
                            tile.IsHinted = false;
                        }
                    }
                }
            }

            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    Tile topTile = null;
                    for (int layer = MAX_LAYERS - 1; layer >= 0; layer--)
                    {
                        if (board[row, col, layer] != null)
                        {
                            topTile = board[row, col, layer];
                            break;
                        }
                    }

                    if (topTile != null && IsTileFree(topTile))
                    {
                        topTile.IsActive = true;
                    }
                }
            }

            hintTiles.Clear();
            isShowingHint = false;

            if (hintTimer != null)
            {
                hintTimer.Stop();
            }

            UpdateButtons();
        }

        private bool IsTileFree(Tile tile)
        {
            int x = tile.Position.X;
            int y = tile.Position.Y;
            int layer = tile.Layer;

            bool leftFree = (x == 0) || (board[y, x - 1, layer] == null);
            bool rightFree = (x == GRID_COLS - 1) || (board[y, x + 1, layer] == null);
            bool topFree = (y == 0) || (board[y - 1, x, layer] == null);
            bool bottomFree = (y == GRID_ROWS - 1) || (board[y + 1, x, layer] == null);

            return leftFree || rightFree || topFree || bottomFree;
        }

        private bool HasValidMoves()
        {
            Dictionary<string, List<Tile>> activeTilesByWord = new Dictionary<string, List<Tile>>();

            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    for (int layer = 0; layer < MAX_LAYERS; layer++)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null && tile.IsActive)
                        {
                            if (!activeTilesByWord.ContainsKey(tile.FullWord))
                                activeTilesByWord[tile.FullWord] = new List<Tile>();
                            activeTilesByWord[tile.FullWord].Add(tile);
                        }
                    }
                }
            }

            foreach (var wordGroup in activeTilesByWord)
            {
                if (wordGroup.Value.Count >= 2)
                {
                    Tile firstPart = wordGroup.Value.FirstOrDefault(t => t.IsFirstPart);
                    Tile secondPart = wordGroup.Value.FirstOrDefault(t => !t.IsFirstPart);

                    if (firstPart != null && secondPart != null && firstPart != secondPart)
                        return true;
                }
            }

            return false;
        }

        private bool IsValidWordMatch(Tile tile1, Tile tile2)
        {
            if (tile1 == null || tile2 == null) return false;
            if (tile1 == tile2) return false;
            if (tile1.FullWord != tile2.FullWord) return false;
            if (!tile1.IsActive || !tile2.IsActive) return false;

            return tile1.IsFirstPart != tile2.IsFirstPart;
        }

        private void HandleTile_Click(object sender, MouseEventArgs e)
        {
            Tile clickedTile = FindTileAtPosition(e.X, e.Y);

            if (clickedTile != null && clickedTile.IsActive)
            {
                if (firstSelectedTile == null)
                {
                    firstSelectedTile = clickedTile;
                    firstSelectedTile.IsSelected = true;
                    this.Invalidate();
                }
                else if (secondSelectedTile == null && clickedTile != firstSelectedTile)
                {
                    secondSelectedTile = clickedTile;

                    if (IsValidWordMatch(firstSelectedTile, secondSelectedTile))
                    {
                        string fullWord = firstSelectedTile.FullWord;

                        int points = 10 * currentLevel;
                        if (fullWord.Length > 6) points += 5;
                        score += points;

                        RemoveTile(firstSelectedTile);
                        RemoveTile(secondSelectedTile);

                        matchesRemaining--;

                        firstSelectedTile = null;
                        secondSelectedTile = null;

                        CalculateActiveTiles();

                        if (matchesRemaining == 0)
                        {
                            hintsAvailable += 2;

                            if (currentLevel == MAX_LEVEL)
                            {
                                MessageBox.Show($"Поздравляем! Вы прошли все уровни!\n" +
                                              $"Итоговый счет: {score}\n" +
                                              $"Подсказок использовано: {hintsUsed}",
                                    "Победа!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                currentLevel = 1;
                                score = 0;
                                hintsUsed = 0;
                            }
                            else
                            {
                                currentLevel++;
                                MessageBox.Show($"Уровень {currentLevel}!\n" +
                                              $"+{pairsIncrement} новых слов\n" +
                                              $"+3 подсказки за прохождение уровня",
                                    "Новый уровень", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            LoadWordsForLevel();
                            CreateBoard();
                            
                        }
                        else if (!HasValidMoves())
                        {
                            // Вместо перезапуска уровня предлагаем перемешать
                            DialogResult result = MessageBox.Show(
                                "Нет возможных ходов. Оставшиеся плитки будут перемешаны.",
                                "Нет ходов",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Question);

                            if (result == DialogResult.OK)
                            {
                                ShuffleRemainingTiles();
                            }
                            
                        }

                        this.Invalidate();
                    }
                    else
                    {
                        if (firstSelectedTile.FullWord == secondSelectedTile.FullWord)
                        {
                            MessageBox.Show("Это части одного слова, но обе первые или обе вторые!\nНужно соединить первую и вторую часть.",
                                "Неверное соединение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            MessageBox.Show($"Не подходит!\n{firstSelectedTile.Text} + {secondSelectedTile.Text} ≠ слово",
                                "Неверное соединение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }

                        secondSelectedTile.IsSelected = true;
                        selectionTimer.Start();
                    }

                    this.Invalidate();
                }
                else if (clickedTile == firstSelectedTile)
                {
                    firstSelectedTile.IsSelected = false;
                    firstSelectedTile = null;
                    this.Invalidate();
                }
            }
        }

        private void RemoveTile(Tile tile)
        {
            board[tile.Position.Y, tile.Position.X, tile.Layer] = null;
        }

        private Tile FindTileAtPosition(int mouseX, int mouseY)
        {
            for (int layer = MAX_LAYERS - 1; layer >= 0; layer--)
            {
                for (int row = GRID_ROWS - 1; row >= 0; row--)
                {
                    for (int col = GRID_COLS - 1; col >= 0; col--)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null && tile.IsActive)
                        {
                            int x = col * TILE_WIDTH + layer * 10;
                            int y = row * TILE_HEIGHT + layer * 10;

                            Rectangle tileRect = new Rectangle(x, y, TILE_WIDTH, TILE_HEIGHT);

                            if (tileRect.Contains(mouseX, mouseY))
                                return tile;
                        }
                    }
                }
            }
            return null;
        }

        private void SelectionTimer_Tick(object sender, EventArgs e)
        {
            if (firstSelectedTile != null)
                firstSelectedTile.IsSelected = false;
            if (secondSelectedTile != null)
                secondSelectedTile.IsSelected = false;

            firstSelectedTile = null;
            secondSelectedTile = null;

            if (selectionTimer != null)
            {
                selectionTimer.Stop();
            }

            this.Invalidate();
        }

        private void DrawBoard(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            for (int layer = 0; layer < MAX_LAYERS; layer++)
            {
                for (int row = 0; row < GRID_ROWS; row++)
                {
                    for (int col = 0; col < GRID_COLS; col++)
                    {
                        Tile tile = board[row, col, layer];
                        if (tile != null)
                        {
                            DrawTile(g, tile);
                        }
                    }
                }
            }

            using (Font font = new Font("Noto Serif", 15, FontStyle.Bold))
            {
                int yPos = GRID_ROWS * TILE_HEIGHT + 60;

                g.DrawString($"Уровень: {currentLevel}/{MAX_LEVEL}", font, Brushes.White, 20, yPos);
                g.DrawString($"Счет: {score}", font, Brushes.White, 180, yPos);
                g.DrawString($"Осталось слов: {matchesRemaining}", font, Brushes.White, 320, yPos);
            }
        }

        private void DrawTile(Graphics g, Tile tile)
        {
            int x = tile.Position.X * TILE_WIDTH + tile.Layer * 10;
            int y = tile.Position.Y * TILE_HEIGHT + tile.Layer * 10;

            Color tileColor = Color.Olive;
            if (!tile.IsActive)
            {
                tileColor = Color.FromArgb(180, 160, 140);
            }
            else if (tile.IsHinted)
            {
                tileColor = Color.Gold;
            }

            Rectangle mainRect = new Rectangle(x, y, TILE_WIDTH, TILE_HEIGHT);
            Rectangle topRect = new Rectangle(x, y - TILE_THICKNESS, TILE_WIDTH, TILE_THICKNESS);
            Rectangle sideRect = new Rectangle(x + TILE_WIDTH - TILE_THICKNESS, y, TILE_THICKNESS, TILE_HEIGHT);

            using (SolidBrush mainBrush = new SolidBrush(tileColor))
            {
                g.FillRectangle(mainBrush, mainRect);
            }

            Color borderColor;
            if (tile.IsActive)
            {
                borderColor = tile.IsFirstPart ? Color.DarkGreen : Color.DarkBlue;
            }
            else
            {
                borderColor = Color.DarkGray;
            }

            using (Pen borderPen = new Pen(borderColor, 2))
            {
                g.DrawRectangle(borderPen, mainRect);
            }

            if (tile.IsSelected)
            {
                using (Pen selectionPen = new Pen(Color.Gold, 3))
                {
                    g.DrawRectangle(selectionPen,
                        new Rectangle(x - 2, y - 2, TILE_WIDTH + 4, TILE_HEIGHT + 4));
                }
            }

            DrawTileText(g, tile, x, y);
        }

        private void DrawTileText(Graphics g, Tile tile, int x, int y)
        {
            string displayText = tile.Text;

            Color textColor;
            if (tile.IsActive)
            {
                textColor = tile.IsFirstPart ? Color.DarkGreen : Color.DarkBlue;
                if (tile.IsHinted)
                {
                    textColor = Color.DarkRed;
                }
            }
            else
            {
                textColor = Color.DarkGray;
            }

            Rectangle textBgRect = new Rectangle(x + 5, y + 25, TILE_WIDTH - 10, 40);
            Color bgColor = tile.IsHinted ? Color.FromArgb(230, 255, 230) : Color.FromArgb(200, 255, 255, 240);
            using (SolidBrush textBgBrush = new SolidBrush(bgColor))
            {
                g.FillRectangle(textBgBrush, textBgRect);
                g.DrawRectangle(Pens.Gray, textBgRect);
            }

            using (Font font = new Font("Noto Serif", tile.IsFirstPart ? 16 : 14,
                tile.IsFirstPart ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(textColor))
            {
                SizeF textSize = g.MeasureString(displayText, font);
                float textX = x + (TILE_WIDTH - textSize.Width) / 2;
                float textY = y + 30;

                g.DrawString(displayText, font, textBrush, textX, textY);
            }

            if (tile.IsActive)
            {
                string partIndicator = tile.IsFirstPart ? "1-я" : "2-я";
                using (Font smallFont = new Font("Noto Serif", 9))
                using (SolidBrush indicatorBrush = new SolidBrush(textColor))
                {
                    g.DrawString(partIndicator, smallFont, indicatorBrush, x + 5, y + 5);
                }
            }
        }

        private void GameForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Owner.Show(); // показываем владельца этой формы (форму главного меню)
        }

        private void btn_End_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("После завершения игры текущий результат не сохранится.\nЗавершить игру?",
                                "Завершение игры", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                StartForm startForm = new StartForm(); // создаём форму с настройками игры
                startForm.Owner = this; // делаем владельца второй формы - эту форму
                Hide(); // скрываем текущую форму
                startForm.Show(); // показываем форму с настройками игры в режиме диалога
            }
            else
            {

            }

        }
    }
}
