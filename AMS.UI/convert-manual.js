const fs = require('fs');
const path = require('path');
const { marked } = require('marked');
const HTMLtoDOCX = require('html-to-docx');

async function convertManual() {
  const mdPath = path.join(__dirname, 'USER_MANUAL.md');
  const outputPath = path.join(__dirname, 'USER_MANUAL.docx');

  const markdown = fs.readFileSync(mdPath, 'utf8');

  // Convert markdown to HTML
  const bodyHtml = marked(markdown);

  const html = `<!DOCTYPE html>
<html>
<head>
  <meta charset="utf-8"/>
  <title>AMS User Manual</title>
</head>
<body>
${bodyHtml}
</body>
</html>`;

  const docxBuffer = await HTMLtoDOCX(html, null, {
    table: { row: { cantSplit: true } },
    footer: true,
    pageNumber: true,
    font: 'Calibri',
    fontSize: 22,
    margins: {
      top: 1440,
      right: 1440,
      bottom: 1440,
      left: 1440,
    },
    title: 'AMS User Manual',
    subject: 'Asset Management System User Manual',
  });

  fs.writeFileSync(outputPath, docxBuffer);
  console.log(`Word document created: ${outputPath}`);
}

convertManual().catch(console.error);
