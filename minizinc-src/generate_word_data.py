#!/usr/bin/env python3
"""
Generate MiniZinc word data with precomputed character codes.
Run this script to create crossword_data.mzn from crossword.mzn
"""

import re

def char_to_int(c):
    """Convert character to integer (A=1, B=2, ..., Z=26, space=27)"""
    c = c.upper()
    if 'A' <= c <= 'Z':
        return ord(c) - ord('A') + 1
    elif c == ' ':
        return 27
    elif c in 'ÉÈÊË':
        return 5  # E
    elif c in 'ÀÂÄ':
        return 1  # A
    elif c in 'ÙÛÜ':
        return 21  # U
    elif c in 'ÎÏ':
        return 9  # I
    elif c in 'ÔÖ':
        return 15  # O
    elif c == 'Ç':
        return 3  # C
    elif c == 'Ñ':
        return 14  # N
    else:
        return 0

def word_to_codes(word, max_len):
    """Convert word to list of character codes, padded with zeros"""
    codes = [char_to_int(c) for c in word]
    codes.extend([0] * (max_len - len(codes)))
    return codes

def parse_words_from_file(filepath):
    """Parse ddor and game arrays from crossword.mzn"""
    with open(filepath, 'r', encoding='utf-8') as f:
        content = f.read()
    
    # Extract ddor array
    ddor_match = re.search(r'array\[1\.\.(\d+)\] of string: ddor=\[(.*?)\];', content, re.DOTALL)
    if ddor_match:
        ddor_str = ddor_match.group(2)
        ddor = re.findall(r'"([^"]*)"', ddor_str)
    else:
        ddor = []
    
    # Extract game array
    game_match = re.search(r'array\[1\.\.(\d+)\] of string: game=\[(.*?)\];', content, re.DOTALL)
    if game_match:
        game_str = game_match.group(2)
        game = re.findall(r'"([^"]*)"', game_str)
    else:
        game = []
    
    return ddor, game

def main():
    import os
    script_dir = os.path.dirname(os.path.abspath(__file__))
    input_file = os.path.join(script_dir, 'crossword.mzn')
    output_file = os.path.join(script_dir, 'crossword_data.mzn')
    
    print(f"Reading words from {input_file}...")
    ddor, game = parse_words_from_file(input_file)
    
    print(f"Found {len(ddor)} ddor words and {len(game)} game words")
    
    all_words = ddor + game
    n_ddor = len(ddor)
    n_game = len(game)
    n_words = len(all_words)
    max_len = max(len(w) for w in all_words)
    
    print(f"Maximum word length: {max_len}")
    
    # Generate word lengths
    word_lens = [len(w) for w in all_words]
    
    # Generate word character codes
    word_codes = []
    for w in all_words:
        word_codes.extend(word_to_codes(w, max_len))
    
    # Write output file
    with open(output_file, 'w', encoding='utf-8') as f:
        f.write(f"% Auto-generated word data for crossword puzzle\n")
        f.write(f"% Generated from crossword.mzn\n\n")
        
        f.write(f"int: n_ddor = {n_ddor};\n")
        f.write(f"int: n_game = {n_game};\n")
        f.write(f"int: n_words = {n_words};\n")
        f.write(f"int: max_len = {max_len};\n\n")
        
        # Word lengths (with 0 for "no word" at index 0)
        f.write(f"% Word lengths (index 0 = no word)\n")
        f.write(f"array[0..n_words] of int: word_len = array1d(0..n_words, [\n")
        f.write(f"    0")  # index 0 = no word
        for i, wl in enumerate(word_lens):
            f.write(f", {wl}")
            if (i + 2) % 20 == 0:
                f.write("\n   ")
        f.write(f"\n]);\n\n")
        
        # Word characters
        f.write(f"% Word characters: word_char[w, p] = char code at position p of word w\n")
        f.write(f"% Index 0 = no word (all zeros), 1-26 = A-Z, 27 = space\n")
        f.write(f"array[0..n_words, 1..max_len] of int: word_char = array2d(0..n_words, 1..max_len, [\n")
        
        # Row for "no word" (index 0)
        f.write(f"    ")
        f.write(", ".join(["0"] * max_len))
        
        # Rows for actual words
        for i, w in enumerate(all_words):
            codes = word_to_codes(w, max_len)
            f.write(f",\n    ")
            f.write(", ".join(str(c) for c in codes))
        
        f.write(f"\n]);\n\n")
        
        # Write header with 10x10 grid info
        f.write(f"% Crossword word data - 10x10 grid\n")
        
        # Keep original string arrays for output display
        f.write(f"array[1..n_ddor] of string: ddor = [\n")
        for i, w in enumerate(ddor):
            f.write(f'    "{w}"')
            if i < len(ddor) - 1:
                f.write(",")
            f.write("\n")
        f.write(f"];\n\n")
        
        f.write(f"array[1..n_game] of string: game = [\n")
        for i, w in enumerate(game):
            f.write(f'    "{w}"')
            if i < len(game) - 1:
                f.write(",")
            if (i + 1) % 10 == 0:
                f.write("\n")
        f.write(f"\n];\n\n")
        
        f.write(f"array[1..n_words] of string: all_words = ddor ++ game;\n")
    
    print(f"Generated {output_file}")
    print(f"Now update crossword_generator.mzn to include 'crossword_data.mzn' instead of 'crossword.mzn'")

if __name__ == "__main__":
    main()
