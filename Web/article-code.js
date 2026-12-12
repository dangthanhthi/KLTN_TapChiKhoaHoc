/* Public display code only. API IDs and legacy submission aliases are unchanged. */
function formatJournalArticleCode(article, legacyCode = '') {
  const item = article && typeof article === 'object' ? article : null;
  const raw = String(item ? (item.maDinhDanh ?? item.MaDinhDanh ?? legacyCode) : legacyCode || (typeof article === 'string' ? article : '')).trim();
  let id = item ? (item.maBaiBao ?? item.MaBaiBao) : article;
  if (!/^\d+$/.test(String(id ?? ''))) {
    const match = /^JST-(?:\d{4}-SUB)?(\d+)$/i.exec(raw);
    id = match ? match[1] : null;
  }
  const number = Number(id);
  return Number.isSafeInteger(number) && number > 0 ? `JST-${String(number).padStart(4, '0')}` : raw;
}

/* The abstract editor saves simple HTML; abstracts are always shown as plain text. */
function plainAbstractText(value) {
  const text = value == null ? '' : String(value);
  const tags = /<\s*\/?\s*(?:p|br|div|span|b|i|u|strong|em|sup|sub|ul|ol|li|h[1-6]|font)\b[^<>]*>/i;
  if (!tags.test(text)) return text;
  const marked = text.replace(/<\s*br\s*\/?\s*>/gi, '\n').replace(/<\s*\/\s*(?:p|div|li|h[1-6])\s*>/gi, '\n');
  const doc = new DOMParser().parseFromString(marked, 'text/html');
  return (doc.body.textContent || '').replace(/ /g, ' ').replace(/[ \t]+\n/g, '\n').replace(/\n{3,}/g, '\n\n').trim();
}
