const express = require('express');
const cors = require('cors');
const path = require('path');
const fs = require('fs');
const crypto = require('crypto');
const mongoose = require('mongoose');
require('dotenv').config();

// Models
const Enquiry = require('../backend/models/Enquiry');
const Employee = require('../backend/models/Employee');
const LeaveApplication = require('../backend/models/LeaveApplication');

// Google Sheets Service
const {
  initGoogleSheets,
  addEnquiryToSheet,
  addEmployeeToSheet,
  updateEmployeeInSheet,
  addLeaveApplicationToSheet,
  updateLeaveApplicationInSheet
} = require('../backend/services/googleSheetsService');

const app = express();
let PORT = parseInt(process.env.PORT || '3000', 10);

app.use(cors());
app.use(express.json({ limit: '10mb' }));
app.use(express.urlencoded({ extended: true, limit: '10mb' }));

const JWT_SECRET = 'SSN_Enterprise_Secret_JWT_Signing_Key_2026_Must_Be_At_Least_32_Bytes_Long!';
const JWT_ISSUER = 'SSNEnterprise';
const JWT_AUDIENCE = 'SSNEnterpriseUsers';

const seedSSNDatabase = require('../backend/services/seedDb');

// --- MONGODB PRIMARY DATABASE CONNECTION ---
const MONGODB_URI = process.env.MONGODB_URI || 'mongodb://localhost:27017/ssn_enterprise';
let isMongoConnected = false;

mongoose.connect(MONGODB_URI, {
  serverSelectionTimeoutMS: 3000
}).then(async () => {
  isMongoConnected = true;
  console.log('✅ Connected to MongoDB primary database:', MONGODB_URI);
  await seedSSNDatabase();
}).catch(err => {
  isMongoConnected = false;
  console.warn('⚠️ MongoDB connection warning (Falling back to local data store if offline):', err.message);
});

// File DB Fallback
const DB_FILE = path.join(__dirname, 'data_store.json');
let dbState = {
  adminUsers: [{
    adminUserId: 'admin',
    fullName: 'Admin / HR',
    email: 'admin@ssninfotech.com',
    mobile: '919888888888',
    passwordHash: 'admin123',
    role: 'Admin',
    isActive: true,
    createdAt: new Date().toISOString()
  }],
  enquiries: [],
  employees: [],
  requests: [],
  holidays: [],
  activities: [],
  settings: {
    AdminUserId: 'admin',
    AdminPassword: 'admin123',
    AdminEmail: 'admin@ssninfotech.com',
    AdminMobile: '919888888888',
    EmployeeDefaultPassword: '1234'
  }
};

function loadDbState() {
  try {
    if (fs.existsSync(DB_FILE)) {
      const data = fs.readFileSync(DB_FILE, 'utf8');
      const loaded = JSON.parse(data);
      if (loaded.adminUsers) dbState.adminUsers = loaded.adminUsers;
      if (loaded.enquiries) dbState.enquiries = loaded.enquiries;
      if (loaded.employees) dbState.employees = loaded.employees;
      if (loaded.requests) dbState.requests = loaded.requests;
      if (loaded.settings) dbState.settings = loaded.settings;
      if (loaded.holidays) dbState.holidays = loaded.holidays;
      if (loaded.activities) dbState.activities = loaded.activities;
    }
  } catch (e) {
    console.error('Error loading data_store.json:', e.message);
  }
}

function saveDbState() {
  try {
    fs.writeFileSync(DB_FILE, JSON.stringify(dbState, null, 2), 'utf8');
  } catch (e) {
    console.error('Error saving data_store.json:', e.message);
  }
}
loadDbState();

// --- JWT HELPERS ---
function base64UrlEncode(strOrBuffer) {
  const base64 = (Buffer.isBuffer(strOrBuffer) ? strOrBuffer : Buffer.from(strOrBuffer)).toString('base64');
  return base64.replace(/=/g, '').replace(/\+/g, '-').replace(/\//g, '_');
}

function base64UrlDecode(str) {
  let base64 = str.replace(/-/g, '+').replace(/_/g, '/');
  while (base64.length % 4) base64 += '=';
  return Buffer.from(base64, 'base64').toString('utf8');
}

function generateJwtToken(userId, name, role, mobile = '', email = '', dept = '') {
  const header = { alg: 'HS256', typ: 'JWT' };
  const now = Math.floor(Date.now() / 1000);
  const exp = now + (24 * 60 * 60);
  const payload = { sub: userId, name, role, mobile, email, dept, iss: JWT_ISSUER, aud: JWT_AUDIENCE, iat: now, exp };

  const headerEncoded = base64UrlEncode(JSON.stringify(header));
  const payloadEncoded = base64UrlEncode(JSON.stringify(payload));
  const unsignedToken = `${headerEncoded}.${payloadEncoded}`;
  const signature = crypto.createHmac('sha256', JWT_SECRET).update(unsignedToken).digest();
  return `${unsignedToken}.${base64UrlEncode(signature)}`;
}

function verifyJwtToken(token) {
  if (!token) return null;
  const parts = token.trim().split('.');
  if (parts.length !== 3) return null;

  const [headerEncoded, payloadEncoded, signatureEncoded] = parts;
  const unsignedToken = `${headerEncoded}.${payloadEncoded}`;
  const expectedSignature = base64UrlEncode(crypto.createHmac('sha256', JWT_SECRET).update(unsignedToken).digest());

  if (signatureEncoded !== expectedSignature) return null;
  try {
    const payload = JSON.parse(base64UrlDecode(payloadEncoded));
    const now = Math.floor(Date.now() / 1000);
    if (payload.exp && now > payload.exp) return null;
    return payload;
  } catch (e) {
    return null;
  }
}

// ----------------------------------------------------
// 1. ENQUIRIES API (Frontend -> Express -> MongoDB -> Google Sheets)
// ----------------------------------------------------
app.post('/api/enquiries', async (req, res) => {
  try {
    const { name, company, email, phone, service, requirement } = req.body;
    if (!name || !email || !requirement) {
      return res.status(400).json({ success: false, message: 'Name, email, and project requirement are required.' });
    }

    const enquiryId = 'ENQ-' + Date.now().toString(36).toUpperCase();
    const dateStr = new Date().toISOString().slice(0, 10);

    const enquiryData = {
      enquiryId,
      date: dateStr,
      name: name.trim(),
      company: company ? company.trim() : '',
      email: email.trim().toLowerCase(),
      phone: phone ? phone.trim() : '',
      service: service ? service.trim() : 'GIS & Mapping',
      requirement: requirement.trim(),
      status: 'NEW',
      googleSheetsSyncStatus: 'PENDING',
      createdAt: new Date()
    };

    // 1. Primary DB (MongoDB)
    let savedDoc = null;
    if (isMongoConnected) {
      try {
        savedDoc = await Enquiry.create(enquiryData);
      } catch (err) {
        console.error('MongoDB Enquiry create error:', err.message);
      }
    }
    dbState.enquiries.unshift(enquiryData);
    saveDbState();

    // 2. Google Sheets Synchronization (Resilient)
    let syncSuccess = false;
    try {
      syncSuccess = await addEnquiryToSheet(enquiryData);
    } catch (sheetErr) {
      console.error(`Google Sheets synchronization failed for enquiry ID: ${enquiryId} - ${sheetErr.message}`);
    }

    const syncStatus = syncSuccess ? 'SYNCED' : 'FAILED';
    if (savedDoc) {
      savedDoc.googleSheetsSyncStatus = syncStatus;
      await savedDoc.save().catch(() => {});
    }

    return res.status(201).json({
      success: true,
      message: 'Enquiry submitted and saved successfully.',
      enquiryId,
      googleSheetsSyncStatus: syncStatus,
      enquiry: enquiryData
    });
  } catch (error) {
    console.error('Error creating enquiry:', error);
    return res.status(500).json({ success: false, message: 'Internal server error while processing enquiry.' });
  }
});

app.get('/api/enquiries', async (req, res) => {
  try {
    if (isMongoConnected) {
      const list = await Enquiry.find().sort({ createdAt: -1 });
      return res.json({ success: true, count: list.length, enquiries: list });
    }
    return res.json({ success: true, count: dbState.enquiries.length, enquiries: dbState.enquiries });
  } catch (e) {
    return res.json({ success: true, count: dbState.enquiries.length, enquiries: dbState.enquiries });
  }
});

// ----------------------------------------------------
// 2. EMPLOYEES API (Frontend -> Backend -> MongoDB -> Google Sheets)
// ----------------------------------------------------
app.post('/api/employees', async (req, res) => {
  try {
    const { employeeId, name, email, phone, department, designation, joiningDate, role, status } = req.body;
    if (!employeeId || !name) {
      return res.status(400).json({ success: false, message: 'Employee ID and Name are required.' });
    }

    const empIdStr = String(employeeId).trim();
    const empData = {
      employeeId: empIdStr,
      name: name.trim(),
      email: email ? email.trim().toLowerCase() : '',
      phone: phone ? phone.trim() : '',
      department: department ? department.trim() : 'Operations',
      designation: designation ? designation.trim() : 'GIS Analyst',
      joiningDate: joiningDate ? joiningDate.trim() : new Date().toISOString().slice(0, 10),
      role: role ? role.trim() : 'Employee',
      status: status ? status.trim() : 'Active',
      googleSheetsSyncStatus: 'PENDING',
      createdAt: new Date(),
      updatedAt: new Date()
    };

    // 1. Primary DB (MongoDB)
    let savedDoc = null;
    if (isMongoConnected) {
      try {
        savedDoc = await Employee.findOneAndUpdate(
          { employeeId: empIdStr },
          empData,
          { upsert: true, new: true }
        );
      } catch (err) {
        console.error('MongoDB Employee upsert error:', err.message);
      }
    }

    const existingIdx = dbState.employees.findIndex(e => String(e.employeeId || e.id) === empIdStr);
    if (existingIdx >= 0) {
      dbState.employees[existingIdx] = { ...dbState.employees[existingIdx], ...empData };
    } else {
      dbState.employees.push({ id: empIdStr, ...empData });
    }
    saveDbState();

    // 2. Google Sheets Synchronization
    let syncSuccess = false;
    try {
      syncSuccess = await addEmployeeToSheet(empData);
    } catch (sheetErr) {
      console.error(`Google Sheets synchronization failed for employee ID: ${empIdStr} - ${sheetErr.message}`);
    }

    const syncStatus = syncSuccess ? 'SYNCED' : 'FAILED';
    if (savedDoc) {
      savedDoc.googleSheetsSyncStatus = syncStatus;
      await savedDoc.save().catch(() => {});
    }

    return res.status(200).json({
      success: true,
      message: 'Employee synchronized successfully.',
      employeeId: empIdStr,
      googleSheetsSyncStatus: syncStatus,
      employee: empData
    });
  } catch (error) {
    console.error('Error in employee creation:', error);
    return res.status(500).json({ success: false, message: 'Internal server error processing employee.' });
  }
});

app.put('/api/employees/:id', async (req, res) => {
  try {
    const empIdStr = req.params.id;
    const updateFields = req.body;
    updateFields.updatedAt = new Date();

    let savedDoc = null;
    if (isMongoConnected) {
      try {
        savedDoc = await Employee.findOneAndUpdate({ employeeId: empIdStr }, updateFields, { new: true });
      } catch (e) {}
    }

    const existingIdx = dbState.employees.findIndex(e => String(e.employeeId || e.id) === empIdStr);
    if (existingIdx >= 0) {
      dbState.employees[existingIdx] = { ...dbState.employees[existingIdx], ...updateFields };
    }
    saveDbState();

    const empObj = savedDoc ? savedDoc.toObject() : (dbState.employees[existingIdx] || { employeeId: empIdStr, ...updateFields });

    let syncSuccess = false;
    try {
      syncSuccess = await updateEmployeeInSheet(empObj);
    } catch (sheetErr) {
      console.error(`Google Sheets synchronization failed for employee ID: ${empIdStr} - ${sheetErr.message}`);
    }

    const syncStatus = syncSuccess ? 'SYNCED' : 'FAILED';
    if (savedDoc) {
      savedDoc.googleSheetsSyncStatus = syncStatus;
      await savedDoc.save().catch(() => {});
    }

    return res.json({ success: true, message: 'Employee updated successfully.', googleSheetsSyncStatus: syncStatus });
  } catch (error) {
    return res.status(500).json({ success: false, message: 'Error updating employee.' });
  }
});

app.get('/api/employees', async (req, res) => {
  try {
    if (isMongoConnected) {
      const list = await Employee.find();
      return res.json({ success: true, count: list.length, employees: list });
    }
    return res.json({ success: true, count: dbState.employees.length, employees: dbState.employees });
  } catch (e) {
    return res.json({ success: true, count: dbState.employees.length, employees: dbState.employees });
  }
});

// ----------------------------------------------------
// 3. LEAVE APPLICATIONS API (Portal -> Express -> MongoDB -> Google Sheets)
// ----------------------------------------------------
app.post('/api/leaves', async (req, res) => {
  try {
    const { employeeId, employeeName, leaveType, startDate, endDate, reason } = req.body;
    if (!employeeId || !startDate || !endDate) {
      return res.status(400).json({ success: false, message: 'Employee ID, start date, and end date are required.' });
    }

    const applicationId = 'LV-' + Date.now().toString(36).toUpperCase();
    const leaveData = {
      applicationId,
      employeeId: String(employeeId).trim(),
      employeeName: employeeName ? employeeName.trim() : 'Employee ' + employeeId,
      leaveType: leaveType ? leaveType.trim() : 'Casual Leave',
      startDate: startDate.trim(),
      endDate: endDate.trim(),
      reason: reason ? reason.trim() : '',
      status: 'PENDING',
      appliedAt: new Date().toISOString().slice(0, 10),
      reviewedBy: '',
      reviewedAt: '',
      googleSheetsSyncStatus: 'PENDING',
      createdAt: new Date()
    };

    // 1. Primary DB (MongoDB)
    let savedDoc = null;
    if (isMongoConnected) {
      try {
        savedDoc = await LeaveApplication.create(leaveData);
      } catch (err) {
        console.error('MongoDB LeaveApplication error:', err.message);
      }
    }
    dbState.requests.unshift({ id: applicationId, type: 'Leave', ...leaveData });
    saveDbState();

    // 2. Google Sheets Synchronization
    let syncSuccess = false;
    try {
      syncSuccess = await addLeaveApplicationToSheet(leaveData);
    } catch (sheetErr) {
      console.error(`Google Sheets synchronization failed for leave application ID: ${applicationId} - ${sheetErr.message}`);
    }

    const syncStatus = syncSuccess ? 'SYNCED' : 'FAILED';
    if (savedDoc) {
      savedDoc.googleSheetsSyncStatus = syncStatus;
      await savedDoc.save().catch(() => {});
    }

    return res.status(201).json({
      success: true,
      message: 'Leave application submitted successfully.',
      applicationId,
      googleSheetsSyncStatus: syncStatus,
      leaveApplication: leaveData
    });
  } catch (error) {
    console.error('Error submitting leave application:', error);
    return res.status(500).json({ success: false, message: 'Internal server error submitting leave application.' });
  }
});

app.put('/api/leaves/:id/status', async (req, res) => {
  try {
    const applicationId = req.params.id;
    const { status, reviewedBy } = req.body;
    if (!status) {
      return res.status(400).json({ success: false, message: 'Status is required.' });
    }

    const reviewedAtStr = new Date().toISOString().slice(0, 10);
    const updateFields = {
      status: String(status).toUpperCase(),
      reviewedBy: reviewedBy || 'Admin / HR',
      reviewedAt: reviewedAtStr
    };

    // 1. Update Primary DB (MongoDB)
    let savedDoc = null;
    if (isMongoConnected) {
      try {
        savedDoc = await LeaveApplication.findOneAndUpdate(
          { applicationId },
          updateFields,
          { new: true }
        );
      } catch (e) {}
    }

    const reqItem = dbState.requests.find(r => r.id === applicationId || r.applicationId === applicationId);
    if (reqItem) {
      reqItem.status = updateFields.status;
      reqItem.reviewedBy = updateFields.reviewedBy;
      reqItem.reviewedAt = updateFields.reviewedAt;
      saveDbState();
    }

    const leaveObj = savedDoc ? savedDoc.toObject() : (reqItem || { applicationId, ...updateFields });

    // 2. Google Sheets Synchronization (UPDATE IN PLACE)
    let syncSuccess = false;
    try {
      syncSuccess = await updateLeaveApplicationInSheet(leaveObj);
    } catch (sheetErr) {
      console.error(`Google Sheets synchronization failed for leave application ID: ${applicationId} - ${sheetErr.message}`);
    }

    const syncStatus = syncSuccess ? 'SYNCED' : 'FAILED';
    if (savedDoc) {
      savedDoc.googleSheetsSyncStatus = syncStatus;
      await savedDoc.save().catch(() => {});
    }

    return res.json({
      success: true,
      message: `Leave application ${applicationId} status updated to ${status}.`,
      googleSheetsSyncStatus: syncStatus
    });
  } catch (error) {
    console.error('Error updating leave status:', error);
    return res.status(500).json({ success: false, message: 'Internal server error updating leave status.' });
  }
});

app.get('/api/leaves', async (req, res) => {
  try {
    if (isMongoConnected) {
      const list = await LeaveApplication.find().sort({ createdAt: -1 });
      return res.json({ success: true, count: list.length, leaveApplications: list });
    }
    const leaves = dbState.requests.filter(r => r.type === 'Leave');
    return res.json({ success: true, count: leaves.length, leaveApplications: leaves });
  } catch (e) {
    return res.json({ success: true, count: 0, leaveApplications: [] });
  }
});

// --- EXISTING AUTH, HOLIDAYS & ACTIVITIES ENDPOINTS ---
app.post('/api/auth/register-admin', (req, res) => {
  const { adminUserId, fullName, email, mobile, password } = req.body;
  if (!adminUserId || !email || !mobile || !password) {
    return res.status(400).json({ success: false, message: 'Please provide Admin Username, Full Name, Email, Mobile, and Password.' });
  }
  const emailClean = email.trim().toLowerCase();
  const userIdClean = adminUserId.trim();
  const nameClean = fullName ? fullName.trim() : 'Admin / HR';
  const passClean = password.trim();

  if (dbState.settings.adminRegistered || dbState.adminUsers.length > 0) {
    return res.status(403).json({ success: false, message: 'Registration locked. Only 1 Administrator account permitted.' });
  }

  const adminObj = { adminUserId: userIdClean, fullName: nameClean, email: emailClean, mobile, passwordHash: passClean, role: 'Admin', isActive: true, updatedAt: new Date().toISOString() };
  dbState.adminUsers = [adminObj];
  dbState.settings.AdminUserId = userIdClean;
  dbState.settings.AdminEmail = emailClean;
  dbState.settings.AdminPassword = passClean;
  dbState.settings.adminRegistered = true;
  saveDbState();

  const token = generateJwtToken(userIdClean, nameClean, 'Admin', mobile, emailClean);
  return res.json({ success: true, token, tokenType: 'Bearer', user: { userId: userIdClean, fullName: nameClean, role: 'Admin', email: emailClean }, message: 'Admin account registered successfully.' });
});

app.post('/api/auth/login', (req, res) => {
  const { userId, password } = req.body;
  if (!userId || !password) {
    return res.status(400).json({ success: false, message: 'Please enter User ID and Password.' });
  }

  const cleanUser = userId.trim().toLowerCase();
  const admin = dbState.adminUsers.find(u =>
    u.adminUserId.toLowerCase() === cleanUser || (u.email && u.email.toLowerCase() === cleanUser)
  );

  if (admin && admin.passwordHash === password) {
    const token = generateJwtToken(admin.adminUserId, admin.fullName, 'Admin', admin.mobile, admin.email);
    return res.json({ success: true, token, user: { userId: admin.adminUserId, name: admin.fullName, role: 'Admin' }, message: 'Admin login successful.' });
  }
  return res.status(401).json({ success: false, message: 'Invalid credentials.' });
});

app.get('/api/auth/me', (req, res) => {
  const authHeader = req.headers['authorization'] || '';
  const token = authHeader.startsWith('Bearer ') ? authHeader.slice(7).trim() : '';
  const payload = verifyJwtToken(token);
  if (!payload) return res.status(401).json({ success: false, message: 'Unauthorized.' });
  return res.json({ success: true, userId: payload.sub, name: payload.name, role: payload.role, email: payload.email });
});

// Static files serving
app.use(express.static(path.join(__dirname, '.')));
app.use((req, res) => {
  res.sendFile(path.join(__dirname, 'index.html'));
});

// START SERVER & RUN GOOGLE SHEETS INITIALIZATION
app.listen(PORT, async () => {
  console.log(`\n==================================================`);
  console.log(`🚀 SSN ENTERPRISE EXPRESS & MONGODB SERVER ACTIVE`);
  console.log(`==================================================`);
  console.log(`• Server URL:         http://localhost:${PORT}/`);
  console.log(`• Homepage:           http://localhost:${PORT}/index.html`);
  console.log(`• Enquiries API:      http://localhost:${PORT}/api/enquiries`);
  console.log(`• Employees API:      http://localhost:${PORT}/api/employees`);
  console.log(`• Leave Apps API:     http://localhost:${PORT}/api/leaves`);
  console.log(`==================================================\n`);

  // Run Google Sheets Initialization setup
  await initGoogleSheets();
});
