/**
 * Export utilities for Admin data tables
 * Supports Excel (CSV) and PDF export
 */

/**
 * Export data to Excel (CSV format) with BOM for Vietnamese characters
 * @param {Array<Object>} data - Array of objects to export
 * @param {Array<{key: string, label: string}>} columns - Column definitions
 * @param {string} filename - File name without extension
 */
export function exportToExcel(data, columns, filename = 'export') {
  if (!data || data.length === 0) return;

  // BOM for UTF-8 to ensure Vietnamese characters work in Excel
  const BOM = '\uFEFF';

  // Header row
  const header = columns.map(col => `"${col.label}"`).join(',');

  // Data rows
  const rows = data.map(item =>
    columns.map(col => {
      let value = typeof col.format === 'function' ? col.format(item[col.key], item) : item[col.key];
      if (value === null || value === undefined) value = '';
      // Escape quotes and wrap in quotes
      value = String(value).replace(/"/g, '""');
      return `"${value}"`;
    }).join(',')
  );

  const csv = BOM + [header, ...rows].join('\n');
  const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });

  downloadBlob(blob, `${filename}_${formatDateForFile()}.csv`);
}

/**
 * Export data to PDF using a print-friendly HTML table
 * @param {Array<Object>} data - Array of objects to export
 * @param {Array<{key: string, label: string}>} columns - Column definitions
 * @param {string} title - Document title
 */
export function exportToPDF(data, columns, title = 'Báo cáo') {
  if (!data || data.length === 0) return;

  const printWindow = window.open('', '_blank');
  if (!printWindow) {
    alert('Vui lòng cho phép popup để xuất PDF');
    return;
  }

  const tableRows = data.map(item =>
    `<tr>${columns.map(col => {
      let value = typeof col.format === 'function' ? col.format(item[col.key], item) : item[col.key];
      return `<td>${value ?? ''}</td>`;
    }).join('')}</tr>`
  ).join('');

  const html = `
    <!DOCTYPE html>
    <html lang="vi">
    <head>
      <meta charset="UTF-8">
      <title>${title}</title>
      <style>
        @import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap');
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { 
          font-family: 'Inter', sans-serif; 
          padding: 2rem; 
          color: #1f2937;
          -webkit-print-color-adjust: exact !important;
          print-color-adjust: exact !important;
        }
        .header {
          display: flex;
          justify-content: space-between;
          align-items: flex-start;
          margin-bottom: 2rem;
          padding-bottom: 1.5rem;
          border-bottom: 3px solid #1e70f1;
        }
        .logo {
          display: flex;
          align-items: center;
          gap: 0.75rem;
        }
        .logo-mark {
          width: 40px;
          height: 40px;
          background: linear-gradient(135deg, #3490fc, #165ade);
          border-radius: 0.5rem;
          display: flex;
          align-items: center;
          justify-content: center;
          color: #fff;
          font-size: 1.25rem;
          font-weight: 700;
        }
        .logo-text {
          font-size: 1.25rem;
          font-weight: 700;
          color: #1f2937;
        }
        .logo-sub {
          font-size: 0.625rem;
          color: #6b7280;
          text-transform: uppercase;
          letter-spacing: 0.1em;
        }
        .meta {
          text-align: right;
          font-size: 0.75rem;
          color: #6b7280;
          line-height: 1.6;
        }
        h1 {
          font-size: 1.25rem;
          font-weight: 700;
          color: #111827;
          margin-bottom: 0.5rem;
        }
        .subtitle {
          font-size: 0.8125rem;
          color: #6b7280;
          margin-bottom: 1.5rem;
        }
        table {
          width: 100%;
          border-collapse: collapse;
          font-size: 0.8125rem;
        }
        thead th {
          background: #f3f4f6;
          padding: 0.625rem 0.75rem;
          text-align: left;
          font-weight: 600;
          color: #374151;
          border-bottom: 2px solid #e5e7eb;
          text-transform: uppercase;
          font-size: 0.6875rem;
          letter-spacing: 0.04em;
        }
        tbody td {
          padding: 0.5rem 0.75rem;
          border-bottom: 1px solid #f3f4f6;
          color: #4b5563;
        }
        tbody tr:nth-child(even) {
          background: #fafbfc;
        }
        .footer {
          margin-top: 2rem;
          padding-top: 1rem;
          border-top: 1px solid #e5e7eb;
          display: flex;
          justify-content: space-between;
          font-size: 0.6875rem;
          color: #9ca3af;
        }
        @media print {
          body { padding: 1rem; }
          .no-print { display: none; }
        }
      </style>
    </head>
    <body>
      <div class="header">
        <div class="logo">
          <div class="logo-mark">📍</div>
          <div>
            <div class="logo-text">TourVN Admin</div>
            <div class="logo-sub">Hệ thống quản lý</div>
          </div>
        </div>
        <div class="meta">
          <div>Ngày xuất: ${new Date().toLocaleDateString('vi-VN')}</div>
          <div>Thời gian: ${new Date().toLocaleTimeString('vi-VN')}</div>
          <div>Tổng số: ${data.length} bản ghi</div>
        </div>
      </div>

      <h1>${title}</h1>
      <p class="subtitle">Dữ liệu được xuất từ hệ thống TourVN Admin</p>

      <table>
        <thead>
          <tr>${columns.map(col => `<th>${col.label}</th>`).join('')}</tr>
        </thead>
        <tbody>${tableRows}</tbody>
      </table>

      <div class="footer">
        <span>© ${new Date().getFullYear()} TourVN - Hệ thống quản lý du lịch</span>
        <span>Trang 1/1</span>
      </div>

      <script>
        window.onload = function() { window.print(); };
      </script>
    </body>
    </html>
  `;

  printWindow.document.write(html);
  printWindow.document.close();
}

/**
 * Download a blob as a file
 */
function downloadBlob(blob, filename) {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = filename;
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  URL.revokeObjectURL(url);
}

/**
 * Format current date for filename
 */
function formatDateForFile() {
  const d = new Date();
  return `${d.getFullYear()}${String(d.getMonth() + 1).padStart(2, '0')}${String(d.getDate()).padStart(2, '0')}`;
}
