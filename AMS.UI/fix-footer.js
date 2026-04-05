const { execSync } = require('child_process');
const fs = require('fs');
const path = require('path');
const JSZip = require('jszip');

const DOCX = path.join(__dirname, 'AMS_User_Manual.docx');
const TEMP = path.join(__dirname, 'AMS_User_Manual_tmp.docx');

// Right-aligned page number footer XML (OOXML)
const FOOTER_XML = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:ftr xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"
       xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
  <w:p>
    <w:pPr>
      <w:pStyle w:val="Footer"/>
      <w:jc w:val="right"/>
    </w:pPr>
    <w:r><w:fldChar w:fldCharType="begin"/></w:r>
    <w:r><w:instrText xml:space="preserve"> PAGE \* MERGEFORMAT </w:instrText></w:r>
    <w:r><w:fldChar w:fldCharType="separate"/></w:r>
    <w:r><w:rPr><w:noProof/></w:rPr><w:t>1</w:t></w:r>
    <w:r><w:fldChar w:fldCharType="end"/></w:r>
  </w:p>
</w:ftr>`;

async function main() {
  // Regenerate to temp file so the main file can be open in Word
  console.log('Generating docx with pandoc...');
  execSync(`pandoc cover.md USER_MANUAL.md -o "${TEMP}"`, { cwd: __dirname });

  const docxBytes = fs.readFileSync(TEMP);
  const zip = await JSZip.loadAsync(docxBytes);

  // ── 1. Add / overwrite footer1.xml ──────────────────────────────────────
  zip.file('word/footer1.xml', FOOTER_XML);

  // ── 2. Ensure [Content_Types].xml knows about the footer ────────────────
  let ct = await zip.file('[Content_Types].xml').async('string');
  const footerCT = '<Override PartName="/word/footer1.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml"/>';
  if (!ct.includes('footer1.xml')) {
    ct = ct.replace('</Types>', footerCT + '\n</Types>');
    zip.file('[Content_Types].xml', ct);
  }

  // ── 3. Add relationship in word/_rels/document.xml.rels ─────────────────
  let rels = await zip.file('word/_rels/document.xml.rels').async('string');
  const footerRel = (id) =>
    `<Relationship Id="${id}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer" Target="footer1.xml"/>`;

  let footerRelId = 'rId100';
  if (!rels.includes('footer1.xml')) {
    rels = rels.replace('</Relationships>', footerRel(footerRelId) + '\n</Relationships>');
    zip.file('word/_rels/document.xml.rels', rels);
  } else {
    // Extract the existing relationship id
    const m = rels.match(/Id="([^"]+)"[^>]+Target="footer1\.xml"/);
    if (m) footerRelId = m[1];
  }

  // ── 4. Patch every sectPr in document.xml to reference the footer ────────
  let doc = await zip.file('word/document.xml').async('string');

  // Remove any existing footerReference entries first (avoid duplicates)
  doc = doc.replace(/<w:footerReference[^/]*\/>/g, '');

  // Insert footerReference before </w:sectPr>
  const footerRef = `<w:footerReference w:type="default" r:id="${footerRelId}"/>`;
  doc = doc.replace(/<\/w:sectPr>/g, footerRef + '</w:sectPr>');

  // Ensure footer is not suppressed
  doc = doc.replace(/<w:titlePg\/>/g, ''); // remove titlePg if present (keeps it simple)
  zip.file('word/document.xml', doc);

  // ── 5. Write output ──────────────────────────────────────────────────────
  const out = await zip.generateAsync({ type: 'nodebuffer', compression: 'DEFLATE' });
  // Try writing to original, fall back to a new name if locked
  const candidates = [DOCX, 'AMS_User_Manual_v2.docx', 'AMS_User_Manual_v3.docx', 'AMS_User_Manual_v4.docx'].map(
    f => path.isAbsolute(f) ? f : path.join(__dirname, f)
  );
  let saved = false;
  for (const candidate of candidates) {
    try {
      fs.writeFileSync(candidate, out);
      fs.unlinkSync(TEMP);
      console.log(`Done! Saved: ${candidate}`);
      saved = true;
      break;
    } catch { /* file locked, try next */ }
  }
  if (!saved) console.error('All output paths are locked. Close the Word documents and retry.');
}

main().catch(console.error);
