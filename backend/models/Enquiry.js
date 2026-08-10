const mongoose = require('mongoose');

const enquirySchema = new mongoose.Schema({
  enquiryId: {
    type: String,
    required: true,
    unique: true
  },
  date: {
    type: String,
    default: () => new Date().toISOString().slice(0, 10)
  },
  name: {
    type: String,
    required: true
  },
  company: {
    type: String,
    default: ''
  },
  email: {
    type: String,
    required: true
  },
  phone: {
    type: String,
    default: ''
  },
  service: {
    type: String,
    default: ''
  },
  requirement: {
    type: String,
    required: true
  },
  status: {
    type: String,
    default: 'NEW'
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

module.exports = mongoose.model('Enquiry', enquirySchema);
