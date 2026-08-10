const mongoose = require('mongoose');

const leaveApplicationSchema = new mongoose.Schema({
  applicationId: {
    type: String,
    required: true,
    unique: true
  },
  employeeId: {
    type: String,
    required: true
  },
  employeeName: {
    type: String,
    required: true
  },
  leaveType: {
    type: String,
    required: true
  },
  startDate: {
    type: String,
    required: true
  },
  endDate: {
    type: String,
    required: true
  },
  reason: {
    type: String,
    default: ''
  },
  status: {
    type: String,
    enum: ['PENDING', 'Pending', 'APPROVED', 'Approved', 'REJECTED', 'Rejected'],
    default: 'PENDING'
  },
  appliedAt: {
    type: String,
    default: () => new Date().toISOString().slice(0, 10)
  },
  reviewedBy: {
    type: String,
    default: ''
  },
  reviewedAt: {
    type: String,
    default: ''
  },
  googleSheetsSyncStatus: {
    type: String,
    enum: ['PENDING', 'SYNCED', 'FAILED'],
    default: 'PENDING'
  },
  createdAt: {
    type: Date,
    default: Date.now
  }
});

module.exports = mongoose.model('LeaveApplication', leaveApplicationSchema);
