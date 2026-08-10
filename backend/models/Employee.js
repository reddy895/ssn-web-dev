const mongoose = require('mongoose');

const employeeSchema = new mongoose.Schema({
  employeeId: {
    type: String,
    required: true,
    unique: true
  },
  name: {
    type: String,
    required: true
  },
  email: {
    type: String,
    default: ''
  },
  phone: {
    type: String,
    default: ''
  },
  department: {
    type: String,
    default: 'Operations'
  },
  designation: {
    type: String,
    default: ''
  },
  joiningDate: {
    type: String,
    default: ''
  },
  role: {
    type: String,
    default: 'Employee'
  },
  status: {
    type: String,
    default: 'Active'
  },
  password: {
    type: String,
    default: '1234'
  },
  grossSalary: {
    type: Number,
    default: 0
  },
  googleSheetsSyncStatus: {
    type: String,
    enum: ['PENDING', 'SYNCED', 'FAILED'],
    default: 'PENDING'
  },
  createdAt: {
    type: Date,
    default: Date.now
  },
  updatedAt: {
    type: Date,
    default: Date.now
  }
});

module.exports = mongoose.model('Employee', employeeSchema);
