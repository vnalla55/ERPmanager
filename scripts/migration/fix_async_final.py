#!/usr/bin/env python3
"""
Final Async Conversion Script - Phase 2
Fixes remaining 107 compilation errors:
- Missing await in inline usage
- Methods not marked async
- Edge cases from first pass
"""

import os
import re
import sys
from typing import Tuple, List

def fix_missing_await_in_line(line: str, line_num: int) -> Tuple[str, bool]:
    """Fix missing await keyword on _apiHelper calls."""
    changed = False

    # Pattern 1: var response = _apiHelper.PostAsync(
    pattern1 = r'^(\s*)(var\s+\w+)\s*=\s*(_apiHelper\.(GetAsync|PostAsync|PutAsync|DeleteAsync)\()'
    match = re.match(pattern1, line)
    if match and 'await' not in line:
        indent, var_decl, api_call = match.group(1), match.group(2), match.group(3)
        line = f"{indent}{var_decl} = await {api_call}" + line[match.end(3):]
        changed = True

    # Pattern 2: ApiResponseModel response = _apiHelper.PostAsync(
    pattern2 = r'^(\s*)(ApiResponseModel\s+\w+)\s*=\s*(_apiHelper\.(GetAsync|PostAsync|PutAsync|DeleteAsync)\()'
    match = re.match(pattern2, line)
    if match and 'await' not in line:
        indent, type_decl, api_call = match.group(1), match.group(2), match.group(3)
        line = f"{indent}{type_decl} = await {api_call}" + line[match.end(3):]
        changed = True

    # Pattern 3: response = _apiHelper.PostAsync(
    pattern3 = r'^(\s*)(\w+)\s*=\s*(_apiHelper\.(GetAsync|PostAsync|PutAsync|DeleteAsync)\()'
    match = re.match(pattern3, line)
    if match and 'await' not in line and match.group(2) != 'var' and match.group(2) != 'ApiResponseModel':
        indent, var_name, api_call = match.group(1), match.group(2), match.group(3)
        line = f"{indent}{var_name} = await {api_call}" + line[match.end(3):]
        changed = True

    return line, changed

def convert_method_signature(file_path: str) -> int:
    """Convert method signatures to async Task<ActionResult>"""
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    original_content = content
    changes = 0

    # Pattern 1: public ActionResult Method( with await inside
    # Find methods that have await but aren't async
    lines = content.split('\n')
    in_method = False
    method_start_line = -1
    method_has_await = False
    method_indent = 0
    new_lines = []

    for i, line in enumerate(lines):
        # Check for method declaration with ActionResult
        method_match = re.match(r'^(\s+)(public|private|protected|internal)\s+(ActionResult|IActionResult|JsonResult)\s+(\w+)\s*\(', line)

        if method_match and 'async' not in line:
            in_method = True
            method_start_line = len(new_lines)
            method_has_await = False
            method_indent = len(method_match.group(1))

        # Check if we're in a method and found await
        if in_method and re.search(r'\bawait\s+', line):
            method_has_await = True

        # Check for method end (closing brace at same indentation level)
        if in_method and line.strip() == '}':
            current_indent = len(line) - len(line.lstrip())
            if current_indent == method_indent:
                # Method ended
                if method_has_await and method_start_line >= 0:
                    # Convert the method signature
                    old_sig = new_lines[method_start_line]

                    # Replace ActionResult with async Task<ActionResult>
                    new_sig = re.sub(
                        r'(public|private|protected|internal)(\s+)(ActionResult|IActionResult|JsonResult)',
                        r'\1\2async Task<\3>',
                        old_sig
                    )

                    if new_sig != old_sig:
                        new_lines[method_start_line] = new_sig
                        changes += 1

                in_method = False
                method_start_line = -1

        new_lines.append(line)

    if changes > 0:
        content = '\n'.join(new_lines)
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(content)

    return changes

def process_file(file_path: str) -> Tuple[int, int]:
    """Process a single file for missing await and method signatures"""
    with open(file_path, 'r', encoding='utf-8') as f:
        lines = f.readlines()

    await_changes = 0
    new_lines = []

    for i, line in enumerate(lines, 1):
        new_line, changed = fix_missing_await_in_line(line.rstrip('\n'), i)
        if changed:
            await_changes += 1
        new_lines.append(new_line + '\n')

    if await_changes > 0:
        with open(file_path, 'w', encoding='utf-8') as f:
            f.writelines(new_lines)

    # Now convert method signatures
    sig_changes = convert_method_signature(file_path)

    return await_changes, sig_changes

def main():
    web_path = r'C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web'

    if not os.path.exists(web_path):
        print(f"Error: Path not found: {web_path}")
        return 1

    print("=" * 70)
    print("FINAL ASYNC CONVERSION - PHASE 2")
    print("Fixing remaining 107 compilation errors")
    print("=" * 70)

    total_await_changes = 0
    total_sig_changes = 0
    files_modified = 0
    total_files = 0

    print("\n[PROCESSING] Adding missing await and converting method signatures...")

    for root, dirs, files in os.walk(web_path):
        for file in files:
            if file.endswith('.cs'):
                total_files += 1
                file_path = os.path.join(root, file)
                await_count, sig_count = process_file(file_path)

                if await_count > 0 or sig_count > 0:
                    files_modified += 1
                    total_await_changes += await_count
                    total_sig_changes += sig_count
                    rel_path = os.path.relpath(file_path, web_path)
                    print(f"  [OK] {rel_path}: +{await_count} await, +{sig_count} async methods")

    print("\n" + "=" * 70)
    print("PHASE 2 COMPLETE")
    print("=" * 70)
    print(f"Files processed: {total_files}")
    print(f"Files modified: {files_modified}")
    print(f"Await keywords added: {total_await_changes}")
    print(f"Method signatures converted: {total_sig_changes}")
    print(f"\nExpected result: 107 errors -> ~5-10 errors")
    print("\nNext: Run 'dotnet build Rogue.sln' to verify")
    print("=" * 70)

    return 0

if __name__ == '__main__':
    sys.exit(main())
