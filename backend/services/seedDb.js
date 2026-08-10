const Employee = require('../models/Employee');
const Enquiry = require('../models/Enquiry');

const defaultSSNEmployees = [
  { employeeId: "13", name: "Ambarish", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 22000.0, email: "ambarish@ssninfotech.com", status: "Active" },
  { employeeId: "31", name: "Amit", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "amit@ssninfotech.com", status: "Active" },
  { employeeId: "9", name: "Anusya", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 26040.0, email: "anusya@ssninfotech.com", status: "Active" },
  { employeeId: "37", name: "Ashwin D", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "ashwin.d@ssninfotech.com", status: "Active" },
  { employeeId: "35", name: "Ashwini", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 20000.0, email: "ashwini@ssninfotech.com", status: "Active" },
  { employeeId: "12", name: "Bhabhni", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 18000.0, email: "bhabhni@ssninfotech.com", status: "Active" },
  { employeeId: "28", name: "Gopika", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 18000.0, email: "gopika@ssninfotech.com", status: "Active" },
  { employeeId: "14", name: "Harish", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 23000.0, email: "harish@ssninfotech.com", status: "Active" },
  { employeeId: "33", name: "Himanshu", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "himanshu@ssninfotech.com", status: "Active" },
  { employeeId: "15", name: "Jeevithan", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 23000.0, email: "jeevithan@ssninfotech.com", status: "Active" },
  { employeeId: "2", name: "KANMANI", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 2128.3, email: "kanmani@ssninfotech.com", status: "Active" },
  { employeeId: "3", name: "KANNA", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 27221.7, email: "kanna@ssninfotech.com", status: "Active" },
  { employeeId: "34", name: "Kashi", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "kashi@ssninfotech.com", status: "Active" },
  { employeeId: "4", name: "Yashas", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "yashas@ssninfotech.com", status: "Active" },
  { employeeId: "5", name: "MANI", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 19758.75, email: "mani@ssninfotech.com", status: "Active" },
  { employeeId: "6", name: "MANJUNATH M", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 22305.0, email: "manjunath@ssninfotech.com", status: "Active" },
  { employeeId: "7", name: "NAGAMANI BK", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 0.0, email: "nagamani@ssninfotech.com", status: "Active" },
  { employeeId: "8", name: "NARAYAN", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 20592.0, email: "narayan@ssninfotech.com", status: "Active" },
  { employeeId: "32", name: "Peter", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "peter@ssninfotech.com", status: "Active" },
  { employeeId: "20", name: "Poorni", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 21000.0, email: "poorni@ssninfotech.com", status: "Active" },
  { employeeId: "1", name: "Sampath", department: "Management", designation: "Owner", role: "Admin", grossSalary: 0.0, email: "sampath@ssninfotech.com", status: "Active" },
  { employeeId: "19", name: "Sandeep", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 20000.0, email: "sandeep@ssninfotech.com", status: "Active" },
  { employeeId: "30", name: "Sebeshwar", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "sebeshwar@ssninfotech.com", status: "Active" },
  { employeeId: "40", name: "Shagup", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 26000.0, email: "shagup@ssninfotech.com", status: "Active" },
  { employeeId: "41", name: "Shushanth", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "shushanth@ssninfotech.com", status: "Active" },
  { employeeId: "11", name: "SRIKANTH", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 26208.0, email: "srikanth@ssninfotech.com", status: "Active" },
  { employeeId: "17", name: "Sudhakar", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 16000.0, email: "sudhakar@ssninfotech.com", status: "Active" },
  { employeeId: "22", name: "Sushma", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "sushma@ssninfotech.com", status: "Active" },
  { employeeId: "16", name: "Aarthi", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "aarthi@ssninfotech.com", status: "Active" },
  { employeeId: "21", name: "Ashmi", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "ashmi@ssninfotech.com", status: "Active" },
  { employeeId: "23", name: "Sushil", department: "Operations", designation: "Gis Analysis", role: "Employee", grossSalary: 15000.0, email: "sushil@ssninfotech.com", status: "Active" }
];

async function seedSSNDatabase() {
  try {
    const existingCount = await Employee.countDocuments();
    if (existingCount === 0) {
      await Employee.insertMany(defaultSSNEmployees);
      console.log(`[MongoDB] Successfully seeded ${defaultSSNEmployees.length} SSN Infotech employees into 'ssn_enterprise' database.`);
    }

    const enquiryCount = await Enquiry.countDocuments();
    if (enquiryCount === 0) {
      await Enquiry.create({
        enquiryId: 'ENQ-SSN-INITIAL',
        date: new Date().toISOString().slice(0, 10),
        name: 'Sampath',
        company: 'SSN Infotech Solutions',
        email: 'sampath@ssninfotech.com',
        phone: '919008926935',
        service: 'GIS & Mapping',
        requirement: 'Initial SSN Enterprise LiDAR and Scan-to-BIM project requirement',
        status: 'NEW'
      });
      console.log(`[MongoDB] Successfully seeded initial SSN Infotech enquiry into 'ssn_enterprise' database.`);
    }
  } catch (err) {
    console.error('[MongoDB Seeding Error]:', err.message);
  }
}

module.exports = seedSSNDatabase;
