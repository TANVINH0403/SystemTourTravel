const fs = require('fs');
const path = require('path');

const srcDir = path.join(__dirname, 'src');

const moves = [
  ['features/admin/tours/TourManagement.jsx', 'features/admin/components/TourManagement.jsx'],
  ['features/admin/bookings/BookingManagement.jsx', 'features/admin/components/BookingManagement.jsx'],
  ['features/admin/staff/StaffManagement.jsx', 'features/admin/components/StaffManagement.jsx'],
  ['features/admin/refunds/RefundManagement.jsx', 'features/admin/components/RefundManagement.jsx'],
  ['features/admin/audit/AuditLogs.jsx', 'features/admin/components/AuditLogs.jsx'],
];

console.log('Restructuring features...');
for (const [oldRel, newRel] of moves) {
  const oldPath = path.join(srcDir, oldRel);
  const newPath = path.join(srcDir, newRel);
  
  if (fs.existsSync(oldPath)) {
    fs.mkdirSync(path.dirname(newPath), { recursive: true });
    if (fs.existsSync(newPath)) fs.unlinkSync(newPath);
    fs.renameSync(oldPath, newPath);
    console.log(`Moved: ${oldRel} -> ${newRel}`);
  }
}

// Clean empty dirs
const emptyDirs = [
  'features/admin/tours',
  'features/admin/bookings',
  'features/admin/staff',
  'features/admin/refunds',
  'features/admin/audit'
];
for(const d of emptyDirs) {
  const p = path.join(srcDir, d);
  if(fs.existsSync(p)) fs.rmdirSync(p);
}

// Update imports
function getAllFiles(dir) {
  let results = [];
  if (!fs.existsSync(dir)) return results;
  const list = fs.readdirSync(dir);
  for (const file of list) {
    const fullPath = path.join(dir, file);
    if (fs.statSync(fullPath).isDirectory()) {
      results = results.concat(getAllFiles(fullPath));
    } else {
      if (fullPath.endsWith('.js') || fullPath.endsWith('.jsx')) {
        results.push(fullPath);
      }
    }
  }
  return results;
}

const allFiles = getAllFiles(srcDir);
for (const file of allFiles) {
  let content = fs.readFileSync(file, 'utf8');
  let original = content;

  content = content.replace(/@features\/admin\/tours\/TourManagement/g, '@features/admin/components/TourManagement');
  content = content.replace(/@features\/admin\/bookings\/BookingManagement/g, '@features/admin/components/BookingManagement');
  content = content.replace(/@features\/admin\/staff\/StaffManagement/g, '@features/admin/components/StaffManagement');
  content = content.replace(/@features\/admin\/refunds\/RefundManagement/g, '@features/admin/components/RefundManagement');
  content = content.replace(/@features\/admin\/audit\/AuditLogs/g, '@features/admin/components/AuditLogs');

  if (content !== original) {
    fs.writeFileSync(file, content, 'utf8');
    console.log(`Updated imports in: ${path.relative(srcDir, file)}`);
  }
}
console.log('Done!');
