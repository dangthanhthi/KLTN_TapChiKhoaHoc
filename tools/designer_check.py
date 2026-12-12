"""Static check that every WinForms *.Designer.cs can still be opened by the VS2022 designer.

The designer only runs the statements inside InitializeComponent() through its CodeDom
serializer. It fails (white "error" page) or silently drops code when that method contains
things it cannot round-trip. This script flags those, plus fields/handlers/resources the
designer will look for and not find.

usage: python designer_check.py <project_dir> [report.md]
"""
import re, sys, os, glob
from collections import defaultdict

ROOT = sys.argv[1]
OUT = sys.argv[2] if len(sys.argv) > 2 else None
SKIP = re.compile(r'[\\/](bin|obj|tests|Backend|docs|\.work)[\\/]')

def read(p):
    with open(p, encoding='utf-8-sig', errors='replace') as f:
        return f.read()

def strip_comments(s):
    s = re.sub(r'/\*.*?\*/', '', s, flags=re.S)
    return re.sub(r'//[^\n]*', '', s)

def method_body(src, name):
    m = re.search(r'void\s+' + name + r'\s*\(\s*\)\s*\{', src)
    if not m: return None
    i, depth = m.end(), 1
    while i < len(src) and depth:
        depth += {'{': 1, '}': -1}.get(src[i], 0); i += 1
    return src[m.end():i - 1]

def statements(body):
    out, cur, depth = [], [], 0
    for ch in body:
        if ch in '({[': depth += 1
        elif ch in ')}]': depth -= 1
        if ch == ';' and depth == 0:
            st = ''.join(cur).strip()
            if st: out.append(st)
            cur = []
        else:
            cur.append(ch)
    return out

# All C# in the WinForms project, to resolve partial classes, handlers and custom control types.
cs_files = [p for p in glob.glob(os.path.join(ROOT, '**', '*.cs'), recursive=True) if not SKIP.search(p)]
class_files = defaultdict(list)          # class name -> files declaring it (partials)
ctor_info = {}                           # class name -> has public/no-arg ctor
for p in cs_files:
    s = strip_comments(read(p))
    for m in re.finditer(r'\b(?:public|internal|sealed|partial|\s)*class\s+(\w+)', s):
        class_files[m.group(1)].append(p)
    for cname in set(m.group(1) for m in re.finditer(r'class\s+(\w+)', s)):
        ctors = re.findall(r'(public|internal|private|protected)?\s+' + cname + r'\s*\(([^)]*)\)\s*(?::\s*(?:base|this)\s*\([^)]*\))?\s*\{', s)
        if ctors:
            ok = any(params.strip() == '' and acc in ('public', '') for acc, params in ctors)
            ctor_info[cname] = ctor_info.get(cname, False) or ok

ALLOWED_THIS_CALLS = {'SuspendLayout', 'ResumeLayout', 'PerformLayout'}

def all_src_of(cls):
    return ''.join(strip_comments(read(p)) for p in class_files.get(cls, []))
results = []
for dp in sorted(glob.glob(os.path.join(ROOT, '**', '*.Designer.cs'), recursive=True)):
    if SKIP.search(dp): continue
    rel = os.path.relpath(dp, ROOT)
    raw = read(dp); src = strip_comments(raw)
    issues, warns = [], []
    cm = re.search(r'partial\s+class\s+(\w+)', src)
    cls = cm.group(1) if cm else None
    body = method_body(src, 'InitializeComponent')
    if cls is None: issues.append('không thấy partial class')
    if body is None:
        issues.append('không có InitializeComponent()')
        results.append((rel, cls, 0, issues, warns)); continue
    sts = statements(body)
    # fields declared in the designer file or in the primary .cs (what the designer reads)
    primary = dp[:-len('.Designer.cs')] + '.cs'
    decl_src = src + (strip_comments(read(primary)) if os.path.exists(primary) else '')
    if not os.path.exists(primary): issues.append('thiếu file chính ' + os.path.basename(primary))
    declared = set()
    # field declarations, including nullable types and "Label a, b, c;" lists
    for m in re.finditer(r'(?:private|internal|protected|public)\s+(?:readonly\s+)?[\w.<>\[\]?]+\??\s+([\w\s,=]+?(?:=[^;]*)?);', decl_src):
        for part in m.group(1).split(','):
            name = part.split('=')[0].strip()
            if re.fullmatch(r'\w+', name): declared.add(name)
    fields_elsewhere = set(re.findall(r'(?:private|internal|protected|public)\s+(?:readonly\s+)?[\w.<>\[\]?]+\??\s+(\w+)\s*(?:=[^;]*)?;', all_src_of(cls)))
    all_src = ''.join(strip_comments(read(p)) for p in class_files.get(cls, []))
    created = 0
    for st in sts:
        one = ' '.join(st.split())
        if re.search(r'=>', one): issues.append('lambda: ' + one[:90])
        if re.match(r'(if|for|foreach|while|switch|do|try|using)\b', one): issues.append('lệnh điều khiển: ' + one[:90])
        if re.match(r'var\s', one): issues.append('khai báo var: ' + one[:90])
        if '$"' in one: issues.append('chuỗi nội suy $"": ' + one[:90])
        if re.search(r'new\s+[\w.]+\s*(\(\s*\))?\s*\{', one) and not re.search(r'new\s+[\w.]+\s*\[\s*\]\s*\{', one):
            issues.append('khởi tạo kiểu new X { ... }: ' + one[:90])
        if '?.' in one or '??' in one: issues.append('toán tử ?. / ??: ' + one[:90])
        for m in re.finditer(r'(?<![\w.])this\.(\w+)\s*\(', one):
            if m.group(1) not in ALLOWED_THIS_CALLS:
                issues.append('gọi hàm tự viết this.%s(): %s' % (m.group(1), one[:80]))
        for m in re.finditer(r'(?<![\w.])([A-Z]\w+)\.(\w+)\s*\(', one):
            owner = m.group(1)
            if owner not in ('System',) and owner in class_files and owner != cls:
                warns.append('gọi hàm tĩnh của project %s.%s(): designer sẽ thay bằng giá trị cố định khi lưu' % (owner, m.group(2)))
        m = re.match(r'(?:this\.)?(\w+)\s*=\s*new\s+([\w.]+)\s*\(', one)
        if m:
            fld, typ = m.group(1), m.group(2).split('.')[-1]
            if fld[0].isupper():        # a property of the form itself (ClientSize, Font...), not a control field
                continue
            created += 1
            if fld not in declared:
                if fld in fields_elsewhere:
                    warns.append('trường %s khai báo ở file partial khác (nên chuyển về .Designer.cs)' % fld)
                else:
                    issues.append('trường %s được tạo nhưng không khai báo ở đâu' % fld)
            if typ in ctor_info and not ctor_info[typ]:
                issues.append('control tự viết %s không có constructor public không tham số' % typ)
        for m in re.finditer(r'\+=\s*(?:new\s+[\w.<>]+\s*\(\s*)?(?:this\.)?(\w+)\s*\)?\s*$', one):
            h = m.group(1)
            if not re.search(r'\bvoid\s+' + h + r'\s*\(', all_src):
                issues.append('thiếu hàm xử lý sự kiện ' + h)
    if re.search(r'\bresources\.', body):
        resx = dp[:-len('.Designer.cs')] + '.resx'
        if not os.path.exists(resx): issues.append('dùng resources nhưng thiếu ' + os.path.basename(resx))
    results.append((rel, cls, created, issues, warns))

bad = [r for r in results if r[3]]
lines = ['# Kiểm tra file Designer (VS2022)', '',
         'Tổng số file Designer: %d. Có lỗi chặn designer: %d. Chỉ cảnh báo: %d.' %
         (len(results), len(bad), len([r for r in results if r[4] and not r[3]])), '',
         '| File | Lớp | Số control tạo trong InitializeComponent | Lỗi | Cảnh báo |', '|---|---|---|---|---|']
for rel, cls, n, iss, w in results:
    lines.append('| %s | %s | %d | %s | %s |' % (rel.replace('\\', '/'), cls, n, '<br>'.join(iss) or 'không', '<br>'.join(sorted(set(w))) or ''))
txt = '\n'.join(lines)
if OUT:
    open(OUT, 'w', encoding='utf-8').write(txt)
print('designer files:', len(results), '| blocking:', len(bad), '| warn-only:', len([r for r in results if r[4] and not r[3]]))
for rel, cls, n, iss, w in results:
    if iss: print('BLOCK', rel, iss[:4])
for rel, cls, n, iss, w in results:
    if w and not iss: print('WARN ', rel, sorted(set(w))[:2])
few = [(rel, n) for rel, cls, n, iss, w in results if n <= 3]
print('designer files creating <=3 controls (UI mostly built in code):', len(few))
for rel, n in few: print('   ', n, rel)
