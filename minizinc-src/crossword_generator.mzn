% Crossword Generator - 10 columns x 10 rows
% Words must start after a black cell (or grid edge)
% Words come from ddor (89 words) or game (10006 words) lists
% Objective: Maximize the number of ddor words placed

include "globals.mzn";

% Grid dimensions: 10 columns, 10 rows
int: COLS = 10;
int: ROWS = 10;

% Include precomputed word data (word lengths and character codes)
include "crossword_data.mzn";

% Character values: 0 = black/padding, 1-26 = A-Z, 27 = space
int: BLACK = 0;

% Decision variables

% Grid cells: 0 = black, 1-26 = letter, 27 = space
array[1..ROWS, 1..COLS] of var 0..27: grid;

% Horizontal word placement: which word starts at each cell (0 = no word)
array[1..ROWS, 1..COLS] of var 0..n_words: h_word;

% Vertical word placement: which word starts at each cell (0 = no word)
array[1..ROWS, 1..COLS] of var 0..n_words: v_word;

% Constraints

% 1. Horizontal word can only start if preceded by black cell or at left edge
constraint forall(r in 1..ROWS, c in 1..COLS) (
    h_word[r,c] > 0 -> (
        (c = 1 \/ grid[r, c-1] = BLACK) /\
        grid[r, c] != BLACK
    )
);

% 2. Vertical word can only start if preceded by black cell or at top edge
constraint forall(r in 1..ROWS, c in 1..COLS) (
    v_word[r,c] > 0 -> (
        (r = 1 \/ grid[r-1, c] = BLACK) /\
        grid[r, c] != BLACK
    )
);

% 3. Horizontal word must fit and end properly
constraint forall(r in 1..ROWS, c in 1..COLS) (
    h_word[r,c] > 0 -> (
        % Word must fit in grid
        c + word_len[h_word[r,c]] - 1 <= COLS /\
        % Word must end at black cell or right edge
        (c + word_len[h_word[r,c]] > COLS \/ grid[r, c + word_len[h_word[r,c]]] = BLACK)
    )
);

% 4. Vertical word must fit and end properly
constraint forall(r in 1..ROWS, c in 1..COLS) (
    v_word[r,c] > 0 -> (
        % Word must fit in grid
        r + word_len[v_word[r,c]] - 1 <= ROWS /\
        % Word must end at black cell or bottom edge
        (r + word_len[v_word[r,c]] > ROWS \/ grid[r + word_len[v_word[r,c]], c] = BLACK)
    )
);

% 5. Match horizontal word letters to grid
constraint forall(r in 1..ROWS, c in 1..COLS, p in 1..max_len where c + p - 1 <= COLS) (
    (h_word[r,c] > 0 /\ p <= word_len[h_word[r,c]]) -> 
        grid[r, c + p - 1] = word_char[h_word[r,c], p]
);

% 6. Match vertical word letters to grid
constraint forall(r in 1..ROWS, c in 1..COLS, p in 1..max_len where r + p - 1 <= ROWS) (
    (v_word[r,c] > 0 /\ p <= word_len[v_word[r,c]]) -> 
        grid[r + p - 1, c] = word_char[v_word[r,c], p]
);

% 7. Every horizontal sequence of 2+ non-black cells must have a word
constraint forall(r in 1..ROWS, c in 1..COLS) (
    ((c = 1 \/ grid[r, c-1] = BLACK) /\ grid[r, c] != BLACK /\ 
     c < COLS /\ grid[r, c+1] != BLACK) ->
    h_word[r, c] > 0
);

% 8. Every vertical sequence of 2+ non-black cells must have a word
constraint forall(r in 1..ROWS, c in 1..COLS) (
    ((r = 1 \/ grid[r-1, c] = BLACK) /\ grid[r, c] != BLACK /\ 
     r < ROWS /\ grid[r+1, c] != BLACK) ->
    v_word[r, c] > 0
);

% 9. No word starts in the middle of a sequence
constraint forall(r in 1..ROWS, c in 2..COLS) (
    (grid[r, c-1] != BLACK /\ grid[r, c] != BLACK) -> h_word[r, c] = 0
);

constraint forall(r in 2..ROWS, c in 1..COLS) (
    (grid[r-1, c] != BLACK /\ grid[r, c] != BLACK) -> v_word[r, c] = 0
);

% 10. No isolated single letters
constraint forall(r in 1..ROWS, c in 1..COLS) (
    grid[r, c] != BLACK -> (
        (c > 1 /\ grid[r, c-1] != BLACK) \/ (c < COLS /\ grid[r, c+1] != BLACK) \/
        (r > 1 /\ grid[r-1, c] != BLACK) \/ (r < ROWS /\ grid[r+1, c] != BLACK)
    )
);

% 11. Single-letter horizontal spans don't have horizontal words
constraint forall(r in 1..ROWS, c in 1..COLS) (
    ((c = 1 \/ grid[r, c-1] = BLACK) /\ grid[r, c] != BLACK /\
     (c = COLS \/ grid[r, c+1] = BLACK)) ->
    h_word[r, c] = 0
);

% 12. Single-letter vertical spans don't have vertical words
constraint forall(r in 1..ROWS, c in 1..COLS) (
    ((r = 1 \/ grid[r-1, c] = BLACK) /\ grid[r, c] != BLACK /\
     (r = ROWS \/ grid[r+1, c] = BLACK)) ->
    v_word[r, c] = 0
);

% 13. Prevent word reuse - each word can only be used once across all placements
constraint alldifferent_except_0(
    [h_word[r,c] | r in 1..ROWS, c in 1..COLS] ++ 
    [v_word[r,c] | r in 1..ROWS, c in 1..COLS]
);

% 14. Prevent all-black grid - require at least one word to be placed
constraint exists(r in 1..ROWS, c in 1..COLS)(h_word[r,c] > 0 \/ v_word[r,c] > 0);

% 15. All placed words must be at least 2 characters long
constraint forall(r in 1..ROWS, c in 1..COLS) (
    h_word[r,c] > 0 -> word_len[h_word[r,c]] >= 2
);
constraint forall(r in 1..ROWS, c in 1..COLS) (
    v_word[r,c] > 0 -> word_len[v_word[r,c]] >= 2
);

% 16. Black cells cannot be adjacent to other black cells
constraint forall(r in 1..ROWS, c in 1..COLS-1) (
    not (grid[r,c] = BLACK /\ grid[r,c+1] = BLACK)
);
constraint forall(r in 1..ROWS-1, c in 1..COLS) (
    not (grid[r,c] = BLACK /\ grid[r+1,c] = BLACK)
);

% 17. Words can only start at positions where they fit
constraint forall(r in 1..ROWS, c in 1..COLS, w in 1..n_words) (
    h_word[r,c] = w -> c + word_len[w] - 1 <= COLS
);
constraint forall(r in 1..ROWS, c in 1..COLS, w in 1..n_words) (
    v_word[r,c] = w -> r + word_len[w] - 1 <= ROWS
);

% 18. Limit black cells to maximum 4 per row (COMMENTED OUT)
%  constraint forall(r in 1..ROWS) (
%     sum(c in 1..COLS)(bool2int(grid[r,c] = BLACK)) <= 4
%  );

% 19. Limit black cells to maximum 5 per column (COMMENTED OUT)
constraint forall(c in 1..COLS) (
    sum(r in 1..ROWS)(bool2int(grid[r,c] = BLACK)) <= 5
);

% 21. Black cells must be at word boundaries only
% If a black cell is followed by a non-black cell horizontally, a horizontal word must start there
%constraint forall(r in 1..ROWS, c in 1..COLS-1) (
%    (grid[r,c] = BLACK /\ grid[r,c+1] != BLACK) -> h_word[r, c+1] > 0
%);
% If a black cell is followed by a non-black cell vertically, a vertical word must start there
%constraint forall(r in 1..ROWS-1, c in 1..COLS) (
%    (grid[r,c] = BLACK /\ grid[r+1,c] != BLACK) -> v_word[r+1, c] > 0
%);

% Count of ddor words (indices 1 to n_ddor)
var int: ddor_h_count = sum(r in 1..ROWS, c in 1..COLS)(
    bool2int(h_word[r,c] >= 1 /\ h_word[r,c] <= n_ddor)
);

var int: ddor_v_count = sum(r in 1..ROWS, c in 1..COLS)(
    bool2int(v_word[r,c] >= 1 /\ v_word[r,c] <= n_ddor)
);

var int: total_ddor = ddor_h_count + ddor_v_count;

% Total words placed (for secondary optimization)
var int: total_words = sum(r in 1..ROWS, c in 1..COLS)(
    bool2int(h_word[r,c] > 0) + bool2int(v_word[r,c] > 0)
);

% Count of 2-letter words placed
var int: two_letter_words = sum(r in 1..ROWS, c in 1..COLS)(
    bool2int((h_word[r,c] > 0 /\ word_len[h_word[r,c]] = 2)) +
    bool2int((v_word[r,c] > 0 /\ word_len[v_word[r,c]] = 2))
);

% Constraint: Maximum 3 two-letter words allowed
constraint two_letter_words <= 3;

% Count of black cells
var int: black_cells = sum(r in 1..ROWS, c in 1..COLS)(
    bool2int(grid[r, c] = BLACK)
);

% Objective: Maximize ddor words, then minimize black cells
% Search strategy: use restarts and random value selection for better exploration
solve :: restart_luby(100)
      :: int_search(
            [h_word[r,c] | r in 1..ROWS, c in 1..COLS] ++ 
            [v_word[r,c] | r in 1..ROWS, c in 1..COLS],
            dom_w_deg, indomain_random
         )
      maximize total_ddor * 1000 - black_cells;

% Output
output [
    "=== CROSSWORD SOLUTION ===\n",
    "DDOR words placed: ", show(total_ddor), " (H:", show(ddor_h_count), " V:", show(ddor_v_count), ")\n",
    "Black cells: ", show(black_cells), "/100 (", show(black_cells * 10 div 10), "%)\n",
    "Two-letter words: ", show(two_letter_words), "/3\n",
    "Grid (█ = black cell):\n\n"
] ++ [
    if fix(grid[r,c]) = 0 then "█" 
    else 
        let { int: v = fix(grid[r,c]) } in
        if v >= 1 /\ v <= 26 then 
            ["A","B","C","D","E","F","G","H","I","J","K","L","M","N","O","P","Q","R","S","T","U","V","W","X","Y","Z"][v]
        else " "
        endif
    endif ++
    if c = COLS then "\n" else "" endif
    | r in 1..ROWS, c in 1..COLS
] ++ [
    "\n\nHorizontal words:\n"
] ++ [
    if fix(h_word[r,c]) > 0 then 
        "  Row " ++ show(r) ++ ", Col " ++ show(c) ++ ": " ++ 
        all_words[fix(h_word[r,c])] ++ 
        (if fix(h_word[r,c]) <= n_ddor then " [DDOR]" else "" endif) ++ "\n"
    else "" endif
    | r in 1..ROWS, c in 1..COLS
] ++ [
    "\nVertical words:\n"
] ++ [
    if fix(v_word[r,c]) > 0 then 
        "  Row " ++ show(r) ++ ", Col " ++ show(c) ++ ": " ++ 
        all_words[fix(v_word[r,c])] ++ 
        (if fix(v_word[r,c]) <= n_ddor then " [DDOR]" else "" endif) ++ "\n"
    else "" endif
    | r in 1..ROWS, c in 1..COLS
];
