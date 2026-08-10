const fs = require('fs');
const path = require('path');
const crypto = require('crypto');

const JWT_SECRET = 'SSN_Enterprise_Secret_JWT_Signing_Key_2026_Must_Be_At_Least_32_Bytes_Long!';

let defaultState = {
  adminUsers: [
    {
      adminUserId: 'admin',
      fullName: 'Admin / HR',
      email: 'admin@ssninfotech.com',
      mobile: '919888888888',
      passwordHash: 'admin123',
      role: 'Admin',
      isActive: true,
      createdAt: new Date().toISOString()
    }
  ],
  holidays: [
    { id: 1, title: "New Year's Day", holidayDate: "2026-01-01", dayOfWeek: "Thursday", type: "Public", description: "General Public Holiday", isOptional: false },
    { id: 2, title: "Republic Day", holidayDate: "2026-01-26", dayOfWeek: "Monday", type: "Public", description: "National Holiday", isOptional: false },
    { id: 3, title: "May Day / Labor Day", holidayDate: "2026-05-01", dayOfWeek: "Friday", type: "Public", description: "International Workers Day", isOptional: false },
    { id: 4, title: "Independence Day", holidayDate: "2026-08-15", dayOfWeek: "Saturday", type: "Public", description: "National Holiday", isOptional: false },
    { id: 5, title: "Gandhi Jayanti", holidayDate: "2026-10-02", dayOfWeek: "Friday", type: "Public", description: "National Holiday", isOptional: false }
  ],
  activities: [
    { id: 101, employeeId: "13", employeeName: "Rajesh Kumar", activityDate: "2026-08-07", category: "Project Work", description: "Completed Salary Master Module Integration & API testing", hoursSpent: 8.0, status: "Completed" },
    { id: 102, employeeId: "13", employeeName: "Rajesh Kumar", activityDate: "2026-08-08", category: "Client Support", description: "Configured Google Sheets & Excel Power Query live link data export", hoursSpent: 7.5, status: "Completed" }
  ]
};

function base64UrlEncode(strOrBuffer) {
  const base64 = (Buffer.isBuffer(strOrBuffer) ? strOrBuffer : Buffer.from(strOrBuffer)).toString('base64');
  return base64.replace(/=/g, '').replace(/\+/g, '-').replace(/\//g, '_');
}

function generateJwtToken(userId, name, role, mobile = '', email = '') {
  const header = { alg: 'HS256', typ: 'JWT' };
  const now = Math.floor(Date.now() / 1000);
  const exp = now + (24 * 60 * 60);
  const payload = { sub: userId, name: name, role: role, mobile: mobile, email: email, iat: now, exp: exp };
  const hEnc = base64UrlEncode(JSON.stringify(header));
  const pEnc = base64UrlEncode(JSON.stringify(payload));
  const sigInput = `${hEnc}.${pEnc}`;
  const sig = crypto.createHmac('sha256', JWT_SECRET).update(sigInput).digest();
  return `${sigInput}.${base64UrlEncode(sig)}`;
}

exports.handler = async (event, context) => {
  const method = event.httpMethod;
  const pathName = event.path.replace(/\/\.netlify\/functions\/api/, '/api');
  let body = {};
  if (event.body) {
    try {
      body = JSON.parse(event.body);
    } catch (e) {
      body = {};
    }
  }

  const headers = {
    'Content-Type': 'application/json; charset=utf-8',
    'Access-Control-Allow-Origin': '*',
    'Access-Control-Allow-Headers': 'Content-Type, Authorization',
    'Access-Control-Allow-Methods': 'GET, POST, OPTIONS'
  };

  if (method === 'OPTIONS') {
    return { statusCode: 204, headers, body: '' };
  }

  // --- API ENDPOINTS ---
  if (pathName.includes('/api/auth/register-admin') && method === 'POST') {
    const { adminUserId, fullName, email, mobile, password } = body;
    if (!adminUserId || !email || !mobile || !password) {
      return { statusCode: 400, headers, body: JSON.stringify({ success: false, message: 'Please provide Admin Username, Full Name, Email, Mobile, and Password.' }) };
    }
    const token = generateJwtToken(adminUserId.trim(), fullName || 'Admin / HR', 'Admin', mobile, email);
    return { statusCode: 200, headers, body: JSON.stringify({ success: true, token, message: 'Admin registered successfully on Netlify.' }) };
  }

  if (pathName.includes('/api/holidays') && method === 'GET') {
    if (pathName.includes('/export')) {
      let csv = 'ID,Title,HolidayDate,DayOfWeek,Type,Description,IsOptional\n';
      defaultState.holidays.forEach(h => {
        csv += `"${h.id}","${(h.title||'').replace(/"/g, '""')}","${h.holidayDate}","${h.dayOfWeek||''}","${h.type||'Public'}","${(h.description||'').replace(/"/g, '""')}","${h.isOptional ? 'Yes' : 'No'}"\n`;
      });
      return {
        statusCode: 200,
        headers: {
          'Content-Type': 'text/csv; charset=utf-8',
          'Content-Disposition': 'attachment; filename="Employee_Holidays_Export.csv"',
          'Access-Control-Allow-Origin': '*'
        },
        body: csv
      };
    }
    return { statusCode: 200, headers, body: JSON.stringify({ success: true, count: defaultState.holidays.length, holidays: defaultState.holidays }) };
  }

  if (pathName.includes('/api/holidays') && method === 'POST') {
    if (pathName.includes('/import')) {
      const items = Array.isArray(body) ? body : (body.holidays || []);
      let importedCount = 0;
      items.forEach(item => {
        if (item.title && item.holidayDate) {
          defaultState.holidays.push({
            id: defaultState.holidays.length + 1,
            title: String(item.title).trim(),
            holidayDate: String(item.holidayDate).trim(),
            dayOfWeek: item.dayOfWeek ? String(item.dayOfWeek).trim() : '',
            type: item.type ? String(item.type).trim() : 'Public',
            description: item.description ? String(item.description).trim() : '',
            isOptional: !!item.isOptional
          });
          importedCount++;
        }
      });
      return { statusCode: 200, headers, body: JSON.stringify({ success: true, message: `Successfully imported ${importedCount} holidays.`, count: importedCount }) };
    }

    const { title, holidayDate, dayOfWeek, type, description, isOptional } = body;
    if (!title || !holidayDate) {
      return { statusCode: 400, headers, body: JSON.stringify({ success: false, message: 'Holiday Title and Date are required.' }) };
    }
    const newH = { id: defaultState.holidays.length + 1, title: title.trim(), holidayDate: holidayDate.trim(), dayOfWeek: dayOfWeek || '', type: type || 'Public', description: description || '', isOptional: !!isOptional };
    defaultState.holidays.push(newH);
    return { statusCode: 201, headers, body: JSON.stringify({ success: true, message: 'Holiday added successfully.', holiday: newH }) };
  }

  if (pathName.includes('/api/activities') && method === 'GET') {
    if (pathName.includes('/export')) {
      let csv = 'ID,EmployeeID,EmployeeName,ActivityDate,Category,Description,HoursSpent,Status\n';
      defaultState.activities.forEach(a => {
        csv += `"${a.id}","${a.employeeId}","${(a.employeeName||'').replace(/"/g, '""')}","${a.activityDate}","${a.category||'General Work'}","${(a.description||'').replace(/"/g, '""')}","${a.hoursSpent||8}","${a.status||'Completed'}"\n`;
      });
      return {
        statusCode: 200,
        headers: {
          'Content-Type': 'text/csv; charset=utf-8',
          'Content-Disposition': 'attachment; filename="Employee_Activities_Export.csv"',
          'Access-Control-Allow-Origin': '*'
        },
        body: csv
      };
    }
    return { statusCode: 200, headers, body: JSON.stringify({ success: true, count: defaultState.activities.length, activities: defaultState.activities }) };
  }

  if (pathName.includes('/api/activities') && method === 'POST') {
    if (pathName.includes('/import')) {
      const items = Array.isArray(body) ? body : (body.activities || []);
      let importedCount = 0;
      items.forEach(item => {
        if (item.employeeId && item.activityDate && item.description) {
          defaultState.activities.unshift({
            id: defaultState.activities.length + 101,
            employeeId: String(item.employeeId).trim(),
            employeeName: item.employeeName ? String(item.employeeName).trim() : 'Employee ' + item.employeeId,
            activityDate: String(item.activityDate).trim(),
            category: item.category ? String(item.category).trim() : 'General Work',
            description: String(item.description).trim(),
            hoursSpent: parseFloat(item.hoursSpent) || 8.0,
            status: item.status ? String(item.status).trim() : 'Completed'
          });
          importedCount++;
        }
      });
      return { statusCode: 200, headers, body: JSON.stringify({ success: true, message: `Successfully imported ${importedCount} activity records.`, count: importedCount }) };
    }

    const { employeeId, employeeName, activityDate, category, description, hoursSpent, status } = body;
    if (!employeeId || !activityDate || !description) {
      return { statusCode: 400, headers, body: JSON.stringify({ success: false, message: 'Employee ID, Date, and Description are required.' }) };
    }
    const newAct = {
      id: defaultState.activities.length + 101,
      employeeId: String(employeeId).trim(),
      employeeName: employeeName ? String(employeeName).trim() : 'Employee ' + employeeId,
      activityDate: String(activityDate).trim(),
      category: category ? String(category).trim() : 'General Work',
      description: String(description).trim(),
      hoursSpent: parseFloat(hoursSpent) || 8.0,
      status: status ? String(status).trim() : 'Completed'
    };
    defaultState.activities.unshift(newAct);
    return { statusCode: 201, headers, body: JSON.stringify({ success: true, message: 'Activity logged successfully.', activity: newAct }) };
  }

  return {
    statusCode: 200,
    headers,
    body: JSON.stringify({ success: true, message: 'SSN Enterprise Netlify Serverless API operational.' })
  };
};
