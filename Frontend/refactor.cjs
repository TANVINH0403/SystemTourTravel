const fs = require('fs');
const path = require('path');

const srcDir = path.join(__dirname, 'src');

const moves = [
  ['features/tours/HomePage.jsx', 'pages/HomePage.jsx'],
  ['features/tours/HomePage.css', 'pages/HomePage.css'],
  ['features/tours/TourListPage.jsx', 'pages/TourListPage.jsx'],
  ['features/tours/TourListPage.css', 'pages/TourListPage.css'],
  ['features/tours/TourDetailPage.jsx', 'pages/TourDetailPage.jsx'],
  ['features/tours/TourDetailPage.css', 'pages/TourDetailPage.css'],
  ['features/booking/BookingPage.jsx', 'pages/BookingPage.jsx'],
  ['features/booking/BookingPage.css', 'pages/BookingPage.css'],
  ['features/booking/BookingResultPage.jsx', 'pages/BookingResultPage.jsx'],
  ['features/booking/MyBookings.jsx', 'pages/MyBookings.jsx'],
  ['features/booking/MyBookings.css', 'pages/MyBookings.css'],
  ['features/dashboard/CustomerDashboard.jsx', 'pages/CustomerDashboard.jsx'],
  ['features/dashboard/CustomerDashboard.css', 'pages/CustomerDashboard.css'],
  ['features/dashboard/AdminDashboard.jsx', 'pages/AdminDashboard.jsx'],
  ['features/dashboard/AdminDashboard.css', 'pages/AdminDashboard.css'],
  ['features/auth/LoginPage.jsx', 'pages/LoginPage.jsx'],
  ['features/auth/RegisterPage.jsx', 'pages/RegisterPage.jsx'],
  ['features/auth/AdminLoginPage.jsx', 'pages/AdminLoginPage.jsx'],
  ['features/auth/AdminLogin.css', 'pages/AdminLogin.css'],
  ['features/auth/Auth.css', 'pages/Auth.css'],
  ['features/auth/AuthContext.jsx', 'context/AuthContext.jsx'],
  ['features/admin/hooks/useAdmin.js', 'hooks/useAdmin.js'],
  ['features/tours/hooks/useTours.js', 'hooks/useTours.js'],
  ['features/booking/hooks/useBooking.js', 'hooks/useBooking.js'],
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

// Ensure hooks dir exists
if (!fs.existsSync(path.join(srcDir, 'hooks'))) {
    fs.mkdirSync(path.join(srcDir, 'hooks'), { recursive: true });
}

// Try to clean up empty dirs
function cleanEmptyDirs(dir) {
    if (!fs.existsSync(dir)) return;
    const files = fs.readdirSync(dir);
    for (const file of files) {
        const fullPath = path.join(dir, file);
        if (fs.statSync(fullPath).isDirectory()) {
            cleanEmptyDirs(fullPath);
        }
    }
    if (fs.readdirSync(dir).length === 0) {
        fs.rmdirSync(dir);
    }
}
cleanEmptyDirs(path.join(srcDir, 'features'));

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

for (const file of allFiles) {
  let content = fs.readFileSync(file, 'utf8');
  let original = content;

  // Replace relative paths with aliases where possible
  // We'll look for import ... from 'relative_path'
  // and transform it to alias
  
  // This is a naive regex but works well for clean codebases
  // matches: import ... from '../../features/...' or import ... from '../components/...'
  content = content.replace(/from\s+['"]((?:\.\.\/|\.\/)+)(.*?)['"]/g, (match, relDots, restPath) => {
    // Resolve the actual path
    const fileDir = path.dirname(file);
    const absoluteTarget = path.resolve(fileDir, relDots + restPath);
    
    // Check if the target is within src/
    if (absoluteTarget.startsWith(srcDir)) {
      const relToSrc = path.relative(srcDir, absoluteTarget).replace(/\\/g, '/');
      
      // Map it to aliases
      const topLevelFolder = relToSrc.split('/')[0];
      const validAliases = ['assets', 'components', 'layouts', 'pages', 'features', 'hooks', 'context', 'redux', 'services', 'utils'];
      
      if (validAliases.includes(topLevelFolder)) {
        return `from '@${relToSrc}'`;
      } else if (relToSrc === 'App.css' || relToSrc === 'index.css' || relToSrc === 'App.jsx' || relToSrc === 'AdminApp.jsx' || relToSrc === 'CustomerApp.jsx') {
        return `from '@/${relToSrc}'`;
      }
    }
    
    return match; // return unchanged if not matching our aliases
  });
  
  // Specific fix for css imports: import '../../features/...'
  content = content.replace(/import\s+['"]((?:\.\.\/|\.\/)+)(.*?)['"]/g, (match, relDots, restPath) => {
    if (match.includes('from ')) return match; // already handled
    
    const fileDir = path.dirname(file);
    const absoluteTarget = path.resolve(fileDir, relDots + restPath);
    if (absoluteTarget.startsWith(srcDir)) {
      const relToSrc = path.relative(srcDir, absoluteTarget).replace(/\\/g, '/');
      const topLevelFolder = relToSrc.split('/')[0];
      const validAliases = ['assets', 'components', 'layouts', 'pages', 'features', 'hooks', 'context', 'redux', 'services', 'utils'];
      
      if (validAliases.includes(topLevelFolder)) {
        return `import '@${relToSrc}'`;
      }
    }
    return match;
  });

  // Since we also moved files, if the file uses absolute paths or we just want to replace old feature paths with new paths
  content = content.replace(/@features\/tours\/HomePage/g, '@pages/HomePage');
  content = content.replace(/@features\/tours\/TourListPage/g, '@pages/TourListPage');
  content = content.replace(/@features\/tours\/TourDetailPage/g, '@pages/TourDetailPage');
  content = content.replace(/@features\/booking\/BookingPage/g, '@pages/BookingPage');
  content = content.replace(/@features\/booking\/BookingResultPage/g, '@pages/BookingResultPage');
  content = content.replace(/@features\/booking\/MyBookings/g, '@pages/MyBookings');
  content = content.replace(/@features\/dashboard\/CustomerDashboard/g, '@pages/CustomerDashboard');
  content = content.replace(/@features\/dashboard\/AdminDashboard/g, '@pages/AdminDashboard');
  content = content.replace(/@features\/auth\/LoginPage/g, '@pages/LoginPage');
  content = content.replace(/@features\/auth\/RegisterPage/g, '@pages/RegisterPage');
  content = content.replace(/@features\/auth\/AdminLoginPage/g, '@pages/AdminLoginPage');
  content = content.replace(/@features\/auth\/AuthContext/g, '@context/AuthContext');
  content = content.replace(/@features\/admin\/hooks\/useAdmin/g, '@hooks/useAdmin');
  content = content.replace(/@features\/tours\/hooks\/useTours/g, '@hooks/useTours');
  content = content.replace(/@features\/booking\/hooks\/useBooking/g, '@hooks/useBooking');
  
  if (content !== original) {
    fs.writeFileSync(file, content, 'utf8');
    console.log(`Updated imports in: ${path.relative(srcDir, file)}`);
  }
}
console.log('Done!');
