using System;

namespace HaimenHospital.Core.Models;

public enum Role {  Patient, Doctor, Receptionist, Admin }
public enum AppointmentStatus {  Booked, Rescheduled, Cancelled, Completed }
public enum RequestStatus {  Pending, Completed, Overdue }
public enum BugStatus { Open, InProgress, Fixed }
