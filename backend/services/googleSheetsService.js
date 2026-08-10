const { google } = require('googleapis');
require('dotenv').config();

const SPREADSHEET_ID = process.env.GOOGLE_SPREADSHEET_ID;

// Initialize Google Auth JWT Client
function getSheetsClient() {
  const clientEmail = process.env.GOOGLE_CLIENT_EMAIL;
  let privateKey = process.env.GOOGLE_PRIVATE_KEY;

  if (!clientEmail || !privateKey || !SPREADSHEET_ID) {
    throw new Error('Google Cloud credentials or SPREADSHEET_ID environment variables are missing.');
  }

  // Format private key handling literal \n characters
  if (privateKey.includes('\\n')) {
    privateKey = privateKey.replace(/\\n/g, '\n');
  }

  const auth = new google.auth.JWT({
    email: clientEmail,
    key: privateKey,
    scopes: ['https://www.googleapis.com/auth/spreadsheets']
  });

  return google.sheets({ version: 'v4', auth });
}

// ----------------------------------------------------
// GOOGLE SHEET INITIALIZATION & SETUP UTILITY
// ----------------------------------------------------
const HEADERS = {
  'ENQUIRIES': ['Enquiry ID', 'Date', 'Name', 'Company', 'Email', 'Phone', 'Service', 'Requirement', 'Status', 'Created At'],
  'EMPLOYEES': ['Employee ID', 'Name', 'Email', 'Phone', 'Department', 'Designation', 'Joining Date', 'Role', 'Status', 'Created At', 'Updated At'],
  'LEAVE APPLICATIONS': ['Application ID', 'Employee ID', 'Employee Name', 'Leave Type', 'Start Date', 'End Date', 'Reason', 'Status', 'Applied At', 'Reviewed By', 'Reviewed At']
};

async function initGoogleSheets() {
  try {
    if (!SPREADSHEET_ID || !process.env.GOOGLE_CLIENT_EMAIL) {
      console.warn('[Google Sheets] Credentials not configured. Skipping automated sheet initialization.');
      return false;
    }

    const sheets = getSheetsClient();
    const spreadsheet = await sheets.spreadsheets.get({ spreadsheetId: SPREADSHEET_ID });
    const existingSheetNames = (spreadsheet.data.sheets || []).map(s => s.properties.title);

    // 1. Create missing tabs
    const missingTabs = Object.keys(HEADERS).filter(tab => !existingSheetNames.includes(tab));
    if (missingTabs.length > 0) {
      const requests = missingTabs.map(tab => ({
        addSheet: { properties: { title: tab } }
      }));
      await sheets.spreadsheets.batchUpdate({
        spreadsheetId: SPREADSHEET_ID,
        resource: { requests }
      });
      console.log(`[Google Sheets] Created missing tabs: ${missingTabs.join(', ')}`);
    }

    // 2. Ensure header rows exist in each tab
    for (const [tab, headerRow] of Object.entries(HEADERS)) {
      const response = await sheets.spreadsheets.values.get({
        spreadsheetId: SPREADSHEET_ID,
        range: `'${tab}'!A1:Z1`
      });

      const rows = response.data.values;
      if (!rows || rows.length === 0 || rows[0].length === 0) {
        await sheets.spreadsheets.values.update({
          spreadsheetId: SPREADSHEET_ID,
          range: `'${tab}'!A1`,
          valueInputOption: 'USER_ENTERED',
          resource: { values: [headerRow] }
        });
        console.log(`[Google Sheets] Headers initialized for tab: ${tab}`);
      }
    }

    console.log('[Google Sheets] Initialization complete. All tabs & headers ready.');
    return true;
  } catch (error) {
    console.error('[Google Sheets Initialization Error]:', error.message);
    return false;
  }
}

// ----------------------------------------------------
// DUPLICATE PREVENTION & ROW UPSERT HELPER
// ----------------------------------------------------
async function upsertRowByUniqueId(sheetTitle, uniqueId, rowValues) {
  const sheets = getSheetsClient();
  const rangeName = `'${sheetTitle}'!A:Z`;

  const response = await sheets.spreadsheets.values.get({
    spreadsheetId: SPREADSHEET_ID,
    range: rangeName
  });

  const rows = response.data.values || [];
  let existingRowIndex = -1;

  // Search column 0 (ID column) for matching uniqueId (skip header at index 0)
  for (let i = 1; i < rows.length; i++) {
    if (rows[i] && String(rows[i][0]).trim() === String(uniqueId).trim()) {
      existingRowIndex = i + 1; // 1-based row index for Google Sheets
      break;
    }
  }

  if (existingRowIndex > 0) {
    // UPDATE existing row
    const targetRange = `'${sheetTitle}'!A${existingRowIndex}`;
    await sheets.spreadsheets.values.update({
      spreadsheetId: SPREADSHEET_ID,
      range: targetRange,
      valueInputOption: 'USER_ENTERED',
      resource: { values: [rowValues] }
    });
    console.log(`[Google Sheets] Updated row ${existingRowIndex} in '${sheetTitle}' for ID: ${uniqueId}`);
  } else {
    // APPEND new row
    await sheets.spreadsheets.values.append({
      spreadsheetId: SPREADSHEET_ID,
      range: `'${sheetTitle}'!A1`,
      valueInputOption: 'USER_ENTERED',
      insertDataOption: 'INSERT_ROWS',
      resource: { values: [rowValues] }
    });
    console.log(`[Google Sheets] Appended new row in '${sheetTitle}' for ID: ${uniqueId}`);
  }
}

// ----------------------------------------------------
// REUSABLE API FUNCTIONS FOR CONTROLLERS / ROUTES
// ----------------------------------------------------

// 1. ENQUIRIES
async function addEnquiryToSheet(enquiry) {
  try {
    const rowValues = [
      enquiry.enquiryId || '',
      enquiry.date || new Date().toISOString().slice(0, 10),
      enquiry.name || '',
      enquiry.company || '',
      enquiry.email || '',
      enquiry.phone || '',
      enquiry.service || '',
      enquiry.requirement || '',
      enquiry.status || 'NEW',
      enquiry.createdAt ? new Date(enquiry.createdAt).toISOString() : new Date().toISOString()
    ];
    await upsertRowByUniqueId('ENQUIRIES', enquiry.enquiryId, rowValues);
    return true;
  } catch (error) {
    console.error(`Google Sheets synchronization failed for enquiry ID: ${enquiry.enquiryId} - ${error.message}`);
    return false;
  }
}

async function updateEnquiryInSheet(enquiry) {
  return await addEnquiryToSheet(enquiry);
}

// 2. EMPLOYEES
async function addEmployeeToSheet(employee) {
  try {
    const rowValues = [
      employee.employeeId || employee.id || '',
      employee.name || '',
      employee.email || '',
      employee.phone || employee.mobile || '',
      employee.department || employee.dept || '',
      employee.designation || employee.role || '',
      employee.joiningDate || '',
      employee.role || '',
      employee.status || 'Active',
      employee.createdAt ? new Date(employee.createdAt).toISOString() : new Date().toISOString(),
      new Date().toISOString()
    ];
    await upsertRowByUniqueId('EMPLOYEES', employee.employeeId || employee.id, rowValues);
    return true;
  } catch (error) {
    console.error(`Google Sheets synchronization failed for employee ID: ${employee.employeeId || employee.id} - ${error.message}`);
    return false;
  }
}

async function updateEmployeeInSheet(employee) {
  return await addEmployeeToSheet(employee);
}

// 3. LEAVE APPLICATIONS
async function addLeaveApplicationToSheet(leave) {
  try {
    const rowValues = [
      leave.applicationId || leave.id || '',
      leave.employeeId || leave.empId || '',
      leave.employeeName || leave.empName || '',
      leave.leaveType || '',
      leave.startDate || leave.fromDate || '',
      leave.endDate || leave.toDate || '',
      leave.reason || '',
      leave.status || 'PENDING',
      leave.appliedAt || leave.createdAt || new Date().toISOString().slice(0, 10),
      leave.reviewedBy || '',
      leave.reviewedAt || ''
    ];
    await upsertRowByUniqueId('LEAVE APPLICATIONS', leave.applicationId || leave.id, rowValues);
    return true;
  } catch (error) {
    console.error(`Google Sheets synchronization failed for leave application ID: ${leave.applicationId || leave.id} - ${error.message}`);
    return false;
  }
}

async function updateLeaveApplicationInSheet(leave) {
  return await addLeaveApplicationToSheet(leave);
}

module.exports = {
  initGoogleSheets,
  addEnquiryToSheet,
  updateEnquiryInSheet,
  addEmployeeToSheet,
  updateEmployeeInSheet,
  addLeaveApplicationToSheet,
  updateLeaveApplicationInSheet
};
