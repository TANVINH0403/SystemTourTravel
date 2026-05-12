const fs = require('fs');
const path = require('path');

const srcDir = path.join(__dirname, 'src');

const moves = [
  // Tours
  ['pages/HomePage.jsx', 'pages/tours/HomePage.jsx'],
  ['pages/HomePage.css', 'pages/tours/HomePage.css'],
  ['pages/TourListPage.jsx', 'pages/tours/TourListPage.jsx'],
  ['pages/TourListPage.css', 'pages/tours/TourListPage.css'],
  ['pages/TourDetailPage.jsx', 'pages/tours/TourDetailPage.jsx'],
  ['pages/TourDetailPage.css', 'pages/tours/TourDetailPage.css'],
  
  // Booking
  ['pages/BookingPage.jsx', 'pages/booking/BookingPage.jsx'],
  ['pages/BookingPage.css', 'pages/booking/BookingPage.css'],
  ['pages/BookingResultPage.jsx', 'pages/booking/BookingResultPage.jsx'],
  ['pages/MyBookings.jsx', 'pages/booking/MyBookings.jsx'],
  ['pages/MyBookings.css', 'pages/booking/MyBookings.css'],
  
  // Dashboard
  ['pages/CustomerDashboard.jsx', 'pages/dashboard/CustomerDashboard.jsx'],
  ['pages/CustomerDashboard.css', 'pages/dashboard/CustomerDashboard.css'],
  ['pages/AdminDashboard.jsx', 'pages/dashboard/AdminDashboard.jsx'],
  ['pages/AdminDashboard.css', 'pages/dashboard/AdminDashboard.css'],
  
  // Auth
  ['pages/LoginPage.jsx', 'pages/auth/LoginPage.jsx'],
  ['pages/RegisterPage.jsx', 'pages/auth/RegisterPage.jsx'],
  ['pages/AdminLoginPage.jsx', 'pages/auth/AdminLoginPage.jsx'],
  ['pages/AdminLogin.css', 'pages/auth/AdminLogin.css'],
  ['pages/Auth.css', 'pages/auth/Auth.css'],
];

// 1. Move files
console.log('Moving files...');
for (const [oldRel, newRel] of moves) {
  const oldPath = path.join(srcDir, oldRel);
  const newPath = path.join(srcDir, newRel);
  
  if (fs.existsSync(oldPath)) {
    fs.mkdirSync(path.dirname(newPath), { recursive: true });
    fs.renameSync(oldPath, newPath);
    console.log(`Moved: ${oldRel} -> ${newRel}`);
  } else {
    console.log(`Not found: ${oldRel}`);
  }
}

// 2. Refactor imports in all files
function getAllFiles(dir) {
  let results = [];
  const list = fs.readdirSync(dir);
  for (const file of list) {
    const fullPath = path.join(dir, file);
    const stat = fs.statSync(fullPath);
    if (stat && stat.isDirectory()) {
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
console.log(`Found ${allFiles.length} files to scan for imports.`);

// Build an array of replacements for @pages/...
// Note: We don't replace css imports because they use relative imports (like import './Auth.css' inside LoginPage.jsx)
// Wait, the previous refactor script replaced ALL absolute paths with @pages/... 
// But the CSS files were imported as import './Auth.css'. Wait! 
// Let's replace the alias imports for components.
for (const file of allFiles) {
  let content = fs.readFileSync(file, 'utf8');
  let original = content;

  // Replacements
  content = content.replace(/@pages\/HomePage/g, '@pages/tours/HomePage');
  content = content.replace(/@pages\/TourListPage/g, '@pages/tours/TourListPage');
  content = content.replace(/@pages\/TourDetailPage/g, '@pages/tours/TourDetailPage');
  
  content = content.replace(/@pages\/BookingPage/g, '@pages/booking/BookingPage');
  content = content.replace(/@pages\/BookingResultPage/g, '@pages/booking/BookingResultPage');
  content = content.replace(/@pages\/MyBookings/g, '@pages/booking/MyBookings');
  
  content = content.replace(/@pages\/CustomerDashboard/g, '@pages/dashboard/CustomerDashboard');
  content = content.replace(/@pages\/AdminDashboard/g, '@pages/dashboard/AdminDashboard');
  
  content = content.replace(/@pages\/LoginPage/g, '@pages/auth/LoginPage');
  content = content.replace(/@pages\/RegisterPage/g, '@pages/auth/RegisterPage');
  content = content.replace(/@pages\/AdminLoginPage/g, '@pages/auth/AdminLoginPage');

  if (content !== original) {
    fs.writeFileSync(file, content, 'utf8');
    console.log(`Updated imports in: ${path.relative(srcDir, file)}`);
  }
}
console.log('Done!');
