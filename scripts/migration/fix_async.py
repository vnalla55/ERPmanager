#!/usr/bin/env python3
"""
Async Conversion Script
Adds 'await' keyword to all _apiHelper method calls and converts methods to async
"""

import os
import re
import sys

def process_file(filepath):
    """Add await to _apiHelper calls in a single file"""
    with open(filepath, 'r', encoding='utf-8') as f:
        content = f.read()

    original_content = content
    changes_made = []

    # Pattern 1: response = _apiHelper.PostAsync(
    pattern1 = re.compile(r'(\s+)(response\s*=\s*)(_apiHelper\.(PostAsync|GetAsync|DeleteAsync|PutAsync)\()')
    if pattern1.search(content):
        content = pattern1.sub(r'\1\2await \3', content)
        changes_made.append('response = await _apiHelper.*')

    # Pattern 2: var response = _apiHelper.PostAsync(
    pattern2 = re.compile(r'(\s+)(var\s+response\s*=\s*)(_apiHelper\.(PostAsync|GetAsync|DeleteAsync|PutAsync)\()')
    if pattern2.search(content):
        content = pattern2.sub(r'\1\2await \3', content)
        changes_made.append('var response = await _apiHelper.*')

    # Pattern 3: ApiResponseModel response = _apiHelper.PostAsync(
    pattern3 = re.compile(r'(\s+)(ApiResponseModel\s+response\s*=\s*)(_apiHelper\.(PostAsync|GetAsync|DeleteAsync|PutAsync)\()')
    if pattern3.search(content):
        content = pattern3.sub(r'\1\2await \3', content)
        changes_made.append('ApiResponseModel response = await _apiHelper.*')

    # Pattern 4: catch already awaited ones (avoid double await)
    content = re.sub(r'await\s+await\s+', 'await ', content)

    if content != original_content:
        with open(filepath, 'w', encoding='utf-8') as f:
            f.write(content)
        return True, changes_made

    return False, []

def convert_method_to_async(filepath):
    """Convert methods containing await to async Task<IActionResult>"""
    with open(filepath, 'r', encoding='utf-8') as f:
        content = f.read()

    original_content = content

    # Find methods with 'await' but not already async
    # Pattern: public IActionResult MethodName(...) that contains 'await'
    lines = content.split('\n')
    new_lines = []
    in_method = False
    method_has_await = False
    method_start_line = 0

    for i, line in enumerate(lines):
        # Check if this is a method declaration
        method_match = re.match(r'(\s+)(public|private|protected|internal)(\s+)(IActionResult|ActionResult<.*>|JsonResult)(\s+)(\w+)\s*\(', line)

        if method_match and 'async' not in line:
            in_method = True
            method_start_line = i
            method_has_await = False

        # Check if method contains await
        if in_method and 'await ' in line:
            method_has_await = True

        # Check for end of method (closing brace at same indentation as method)
        if in_method and method_has_await and line.strip() == '}' and i > method_start_line:
            # Convert the method declaration to async
            method_line = new_lines[method_start_line]
            if 'IActionResult' in method_line and 'async' not in method_line:
                # public IActionResult Method() -> public async Task<IActionResult> Method()
                new_lines[method_start_line] = re.sub(
                    r'(public|private|protected|internal)(\s+)(IActionResult)',
                    r'\1\2async Task<IActionResult>',
                    method_line
                )
            in_method = False

        new_lines.append(line)

    content = '\n'.join(new_lines)

    if content != original_content:
        with open(filepath, 'w', encoding='utf-8') as f:
            f.write(content)
        return True

    return False

def main():
    web_path = r'C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web'

    if not os.path.exists(web_path):
        print(f"Error: Path not found: {web_path}")
        return 1

    print("=" * 60)
    print("ASYNC CONVERSION SCRIPT")
    print("=" * 60)

    files_with_await = 0
    files_converted_to_async = 0
    total_files = 0

    # Step 1: Add await keywords
    print("\n[Step 1/2] Adding 'await' keywords to _apiHelper calls...")
    for root, dirs, files in os.walk(web_path):
        for file in files:
            if file.endswith('.cs'):
                total_files += 1
                filepath = os.path.join(root, file)
                changed, patterns = process_file(filepath)
                if changed:
                    files_with_await += 1
                    print(f"  [OK] {os.path.relpath(filepath, web_path)}")

    print(f"\n  Files modified: {files_with_await}/{total_files}")

    # Step 2: Convert methods to async
    print("\n[Step 2/2] Converting methods to async Task<IActionResult>...")
    for root, dirs, files in os.walk(web_path):
        for file in files:
            if file.endswith('.cs'):
                filepath = os.path.join(root, file)
                if convert_method_to_async(filepath):
                    files_converted_to_async += 1
                    print(f"  [OK] {os.path.relpath(filepath, web_path)}")

    print(f"\n  Methods converted: {files_converted_to_async} files")

    print("\n" + "=" * 60)
    print("CONVERSION COMPLETE")
    print("=" * 60)
    print(f"Files with await added: {files_with_await}")
    print(f"Files with async methods: {files_converted_to_async}")
    print("\nNext: Run 'dotnet build Rogue.sln' to verify")
    print("=" * 60)

    return 0

if __name__ == '__main__':
    sys.exit(main())
