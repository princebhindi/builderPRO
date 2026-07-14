-- ================================================
-- Construction Management System - Seed Data
-- 10 rows per table
-- ================================================

USE ConstructionDb;
GO

-- ─── 1. Users (already has admin, adding more) ───
SET IDENTITY_INSERT Users ON;
INSERT INTO Users (Id, Username, PasswordHash, Role) VALUES
(2,  'manager1',    'manager123',    'Site Manager'),
(3,  'accountant1', 'account123',    'Accountant'),
(4,  'manager2',    'manager123',    'Site Manager'),
(5,  'manager3',    'manager123',    'Site Manager'),
(6,  'accountant2', 'account123',    'Accountant'),
(7,  'manager4',    'manager123',    'Site Manager'),
(8,  'accountant3', 'account123',    'Accountant'),
(9,  'manager5',    'manager123',    'Site Manager'),
(10, 'manager6',    'manager123',    'Site Manager');
SET IDENTITY_INSERT Users OFF;
GO

-- ─── 2. Projects ───
INSERT INTO Projects (Name, Location, Budget, StartDate, EndDate, Status) VALUES
('Skyline Residency Phase 1',    'Bandra, Mumbai',        45000000, '2024-01-15', '2025-06-30', 1),
('Green Valley Township',        'Pune, Maharashtra',     78000000, '2023-09-01', '2025-12-31', 1),
('Royal Heights Tower',          'Andheri, Mumbai',       92000000, '2024-03-01', '2026-03-31', 0),
('Sunrise Apartments',           'Thane, Mumbai',         35000000, '2023-06-01', '2024-12-31', 2),
('Pearl Business Park',          'BKC, Mumbai',          120000000, '2024-05-01', '2026-12-31', 0),
('Emerald Villa Project',        'Lonavala, Pune',        28000000, '2024-07-01', '2025-10-31', 1),
('Metro Commercial Complex',     'Dadar, Mumbai',         55000000, '2023-11-01', '2025-05-31', 1),
('Coastal Heritage Society',     'Alibag, Raigad',        18000000, '2024-02-01', '2025-08-31', 1),
('Tech Hub Office Tower',        'Navi Mumbai',           88000000, '2024-08-01', '2027-01-31', 0),
('City Central Mall & Residency','Worli, Mumbai',        150000000, '2024-09-15', '2028-03-31', 0);
GO

-- ─── 3. Suppliers ───
INSERT INTO Suppliers (Name, ContactInfo, Address) VALUES
('Shree Cement Corporation',     '9821001001', 'MIDC, Pune'),
('Steel India Pvt Ltd',          '9821002002', 'Bhiwandi, Thane'),
('Maharashtra Bricks & Tiles',   '9821003003', 'Nashik, Maharashtra'),
('QuickSand Aggregates',         '9821004004', 'Kalyan, Mumbai'),
('Rathi Steel Industries',       '9821005005', 'Nagpur, Maharashtra'),
('Premier Paint & Chemicals',    '9821006006', 'Andheri, Mumbai'),
('Everest Building Materials',   '9821007007', 'Navi Mumbai'),
('Reliable Hardware Traders',    '9821008008', 'Dadar, Mumbai'),
('AK Plumbing Supplies',         '9821009009', 'Thane'),
('Modern Electrical Wholesale',  '9821000010', 'Kurla, Mumbai');
GO

-- ─── 4. MaterialItems ───
INSERT INTO MaterialItems (Name, Unit, CurrentStock, MinimumStockLevel) VALUES
('OPC 43 Grade Cement',   'Bags',        850,  200),
('TMT Steel Bars 10mm',   'Tons',         42,   10),
('TMT Steel Bars 12mm',   'Tons',         38,   10),
('Red Bricks (Class A)',  'Thousands',   180,   50),
('M-Sand (River Sand)',   'Cubic Meters', 95,   30),
('20mm Stone Aggregate',  'Cubic Meters', 65,   20),
('Waterproofing Chemical','Liters',      420,  100),
('ACC White Cement',      'Bags',        120,   40),
('PVC Pipes 4 Inch',      'Pieces',      340,   80),
('Ceramic Floor Tiles',   'Boxes',       500,  100);
GO

-- ─── 5. Sites ───
INSERT INTO Sites (ProjectId, SupervisorId, Name, Location) VALUES
(1, 2, 'Block A - Foundation',     'Plot No. 5, Bandra West'),
(1, 3, 'Block B - Superstructure', 'Plot No. 6, Bandra West'),
(2, 4, 'Tower 1 - Excavation',     'Green Valley Sector 1'),
(2, 5, 'Tower 2 - Foundation',     'Green Valley Sector 2'),
(3, 2, 'Podium Level',             'Royal Heights Main Site'),
(4, 6, 'Wing A - Completed',       'Sunrise Main Gate'),
(5, 7, 'Phase 1 - Basement',       'BKC Plot 12-A'),
(6, 3, 'Villa Zone A',             'Lonavala Hills'),
(7, 4, 'Commercial Block 1',       'Dadar TT Circle'),
(8, 5, 'Zone B - Landscaping',     'Alibag Coastal Area');
GO

-- ─── 6. Contractors ───
INSERT INTO Contractors (Name, CompanyName, ContactInfo) VALUES
('Ramesh Patil',      'Patil Construction Works',    '9870011001'),
('Suresh Kumar',      'Kumar Builders Pvt Ltd',      '9870011002'),
('Mahesh Shah',       'Shah & Sons Contractors',     '9870011003'),
('Dinesh Tiwari',     'Tiwari Civil Engineers',      '9870011004'),
('Rajesh Verma',      'Verma Infrastructure Group',  '9870011005'),
('Ashok Desai',       'Desai Contracts Firm',        '9870011006'),
('Pramod Joshi',      'Joshi Building Solutions',    '9870011007'),
('Santosh Gupta',     'Gupta Construction Ltd',      '9870011008'),
('Vijay Rane',        'Rane Civil Projects',         '9870011009'),
('Deepak Chavan',     'Chavan Infrastructure Works', '9870011010');
GO

-- ─── 7. Workers ───
INSERT INTO Workers (Name, ContractorId, DailyWageRate, WorkerType) VALUES
('Mohammed Rafiq',   1, 750,  'Mason'),
('Raju Bansode',     1, 700,  'Helper'),
('Shyam Lal',        2, 900,  'Carpenter'),
('Ganesh Waghmare',  2, 850,  'Electrician'),
('Kiran Pawar',      3, 800,  'Plumber'),
('Rajaram Salve',    3, 700,  'Helper'),
('Sunil Yadav',      4, 950,  'Mason'),
('Bharat Sawant',    4, 750,  'Welder'),
('Nandu Kamble',     5, 700,  'Helper'),
('Akbar Khan',       5, 850,  'Supervisor');
GO

-- ─── 8. Attendance ───
INSERT INTO Attendance (WorkerId, SiteId, Date, Status) VALUES
(1, 1, '2024-12-01', 'Present'),
(2, 1, '2024-12-01', 'Present'),
(3, 2, '2024-12-01', 'Absent'),
(4, 2, '2024-12-01', 'Present'),
(5, 3, '2024-12-01', 'HalfDay'),
(6, 3, '2024-12-01', 'Present'),
(7, 4, '2024-12-01', 'Present'),
(8, 4, '2024-12-01', 'Present'),
(9, 5, '2024-12-01', 'Absent'),
(10,5, '2024-12-01', 'Present');
GO

-- ─── 9. Expenses ───
INSERT INTO Expenses (ProjectId, SiteId, ExpenseType, Amount, Date, Description) VALUES
(1, 1, 'Material',   350000, '2024-11-01', 'Cement & Steel purchase - Block A'),
(1, 2, 'Labour',     125000, '2024-11-05', 'Monthly labour wages - Block B'),
(2, 3, 'Material',   480000, '2024-11-02', 'TMT bars & sand - Tower 1'),
(2, 4, 'Equipment',   75000, '2024-11-10', 'JCB machine rental - Tower 2'),
(3, 5, 'Material',   620000, '2024-11-03', 'Foundation concrete & shuttering'),
(4, 6, 'Labour',      90000, '2024-11-08', 'Finishing work wages'),
(5, 7, 'Equipment',  180000, '2024-11-06', 'Piling machine charges'),
(6, 8, 'Material',   210000, '2024-11-09', 'Bricks & tiles - Villa A'),
(7, 9, 'Other',       45000, '2024-11-11', 'Site security & temporary fencing'),
(8,10, 'Material',   160000, '2024-11-12', 'Landscaping materials - Zone B');
GO

-- ─── 10. InventoryTransactions ───
INSERT INTO InventoryTransactions (MaterialItemId, Quantity, TransactionType, Date, SiteId, Remarks) VALUES
(1, 200, 'In',  '2024-11-01', 1, 'Cement delivery from Shree Corp'),
(2,  10, 'In',  '2024-11-02', 1, 'Steel bars delivery'),
(1,  50, 'Out', '2024-11-05', 1, 'Used in Block A foundation'),
(3,  20, 'In',  '2024-11-06', 2, 'Steel 12mm for superstructure'),
(4, 100, 'In',  '2024-11-07', 3, 'Red bricks delivery - Tower 1'),
(5,  30, 'Out', '2024-11-08', 3, 'Sand used in mix - Tower 1'),
(6,  20, 'In',  '2024-11-09', 4, 'Aggregate for foundation'),
(7,  50, 'Out', '2024-11-10', 5, 'Waterproofing chemical - Podium'),
(9, 100, 'In',  '2024-11-11', 6, 'PVC pipes delivery'),
(10, 80, 'In',  '2024-11-12', 8, 'Tiles for Villa A bathrooms');
GO

-- ─── 11. MaterialUsages (Site-wise) ───
INSERT INTO MaterialUsages (SiteId, MaterialName, Quantity, DateUsed) VALUES
(1, 'OPC Cement',    50.00, '2024-11-05'),
(1, 'TMT 10mm',       2.50, '2024-11-06'),
(2, 'TMT 12mm',       3.00, '2024-11-07'),
(2, 'River Sand',    15.00, '2024-11-08'),
(3, 'Red Bricks',    40.00, '2024-11-09'),
(3, 'Stone Aggregate',12.00, '2024-11-10'),
(4, 'OPC Cement',    30.00, '2024-11-11'),
(5, 'Waterproofing', 20.00, '2024-11-12'),
(8, 'Ceramic Tiles', 25.00, '2024-11-13'),
(9, 'PVC Pipes',     45.00, '2024-11-14');
GO

-- ─── 12. WorkProgresses ───
INSERT INTO WorkProgresses (SiteId, Date, Description, CompletionPercentage) VALUES
(1, '2024-11-01', 'Excavation completed, PCC done',         35.00),
(1, '2024-11-15', 'Foundation columns poured',              55.00),
(2, '2024-11-01', 'Shuttering for 3rd floor in progress',   48.00),
(3, '2024-11-01', 'Soil testing & layout completed',        10.00),
(3, '2024-11-20', 'Piling work 40% done',                   20.00),
(4, '2024-11-01', 'Foundation raft slab started',           15.00),
(5, '2024-11-01', 'Podium slab casting in progress',        30.00),
(6, '2024-11-01', 'Wing A plastering & painting done',      90.00),
(8, '2024-11-01', 'Villa A plumbing rough-in done',         60.00),
(9, '2024-11-01', 'Commercial block structure complete',    75.00);
GO

-- ─── 13. PurchaseOrders ───
INSERT INTO PurchaseOrders (SupplierId, MaterialItemId, Quantity, OrderDate, Status) VALUES
(1,  1, 500.00, '2024-10-15', 'Delivered'),
(2,  2,  20.00, '2024-10-16', 'Delivered'),
(2,  3,  15.00, '2024-10-17', 'Pending'),
(3,  4, 200.00, '2024-10-18', 'Delivered'),
(4,  5,  50.00, '2024-10-20', 'Delivered'),
(4,  6,  40.00, '2024-10-22', 'Pending'),
(5,  7, 100.00, '2024-10-25', 'Processing'),
(6,  8, 150.00, '2024-10-28', 'Delivered'),
(9,  9, 200.00, '2024-11-01', 'Pending'),
(10,10, 300.00, '2024-11-05', 'Processing');
GO

-- ─── 14. Clients ───
INSERT INTO Clients (Name, ContactInfo, Address, DocumentId) VALUES
('Abhishek Sharma',   '9911001001', 'Flat 12, Palm Grove, Bandra',     'AABCS1234A'),
('Priya Mehta',       '9911002002', 'Bungalow 3, Sea View, Juhu',      'BBBPM4567B'),
('Rajan Kapoor',      '9911003003', 'Plot 7, Andheri West, Mumbai',    'CCCPK8901C'),
('Sneha Joshi',       '9911004004', 'Wing B, Thane Heights, Thane',    'DDDSJ2345D'),
('Anil Desai',        '9911005005', '14/5 Shivaji Nagar, Pune',        'EEEADX6789E'),
('Kavita Rao',        '9911006006', 'Row House 9, Lonavala',           'FFFKR3456F'),
('Sameer Khan',       '9911007007', 'Tower 2B, Navi Mumbai',           'GGGSK7890G'),
('Deepika Verma',     '9911008008', 'A-201 Worli Sea Face, Mumbai',    'HHHDV1234H'),
('Rohit Patil',       '9911009009', '5, MG Road, Dadar, Mumbai',       'IIIPRP5678I'),
('Manisha Singh',     '9911000010', 'C-308, Powai Lake View, Mumbai',  'JJJMS9012J');
GO

-- ─── 15. Flats ───
INSERT INTO Flats (ProjectId, FlatNumber, Floor, BHK, AreaSqFt, TotalPrice, Status) VALUES
(1, 'A-101', 1, '2BHK', 950,  8500000,  'Booked'),
(1, 'A-201', 2, '2BHK', 950,  8700000,  'Available'),
(1, 'A-301', 3, '3BHK', 1350, 12500000, 'Booked'),
(1, 'B-101', 1, '1BHK', 620,  5500000,  'Available'),
(2, 'T1-501',5, '3BHK', 1400, 14000000, 'Booked'),
(2, 'T2-201',2, '2BHK', 980,  9800000,  'Available'),
(4, 'W-A-01',1, '2BHK', 900,  7600000,  'Sold'),
(4, 'W-A-02',1, '2BHK', 900,  7600000,  'Available'),
(6, 'V-01',  1, '4BHK', 2800, 28000000, 'Booked'),
(6, 'V-02',  1, '3BHK', 1900, 19000000, 'Available');
GO

-- ─── 16. Bookings ───
INSERT INTO Bookings (ClientId, FlatId, BookingDate, AgreedPrice, BookingAmount, TotalPaid, PendingAmount, Status) VALUES
(1,  1,  '2024-11-01', 8500000,  500000,  2000000,  6500000,  'Active'),
(2,  3,  '2024-10-15', 12500000, 1000000, 3500000,  9000000,  'Active'),
(3,  5,  '2024-11-10', 14000000, 1000000, 2000000,  12000000, 'Active'),
(4,  7,  '2024-09-01', 7600000,  500000,  7600000,  0,        'Completed'),
(5,  9,  '2024-11-20', 28000000, 2000000, 5000000,  23000000, 'Active'),
(6,  2,  '2024-12-01', 8700000,  700000,  700000,   8000000,  'Active'),
(7,  6,  '2024-10-20', 9800000,  800000,  2500000,  7300000,  'Active'),
(8,  10, '2024-11-25', 19000000, 1500000, 3000000,  16000000, 'Active'),
(9,  4,  '2024-09-15', 5500000,  500000,  2000000,  3500000,  'Active'),
(10, 8,  '2024-12-05', 7600000,  600000,  600000,   7000000,  'Active');
GO

-- ─── 17. Installments ───
INSERT INTO Installments (BookingId, InstallmentNumber, AmountDue, DueDate, AmountPaid, PaidDate, Status) VALUES
(1, 1, 2000000, '2024-11-01', 2000000, '2024-11-01', 'Paid'),
(1, 2, 2000000, '2025-02-01', 0,       NULL,          'Pending'),
(2, 1, 3000000, '2024-10-15', 3000000, '2024-10-15', 'Paid'),
(2, 2, 3000000, '2025-01-15', 0,       NULL,          'Pending'),
(3, 1, 2000000, '2024-11-10', 2000000, '2024-11-10', 'Paid'),
(4, 1, 4000000, '2024-09-01', 4000000, '2024-09-01', 'Paid'),
(4, 2, 3100000, '2024-10-01', 3100000, '2024-10-01', 'Paid'),
(5, 1, 5000000, '2024-11-20', 5000000, '2024-11-20', 'Paid'),
(6, 1, 700000,  '2024-12-01', 700000,  '2024-12-01', 'Paid'),
(7, 1, 2500000, '2024-10-20', 2500000, '2024-10-20', 'Paid');
GO

-- ─── 18. Receipts ───
INSERT INTO Receipts (BookingId, InstallmentId, AmountReceived, DateReceived, PaymentMethod, ReferenceNumber) VALUES
(1, 1, 2000000, '2024-11-01', 'Bank Transfer', 'HDFC-TXN-001-NOV24'),
(2, 3, 3000000, '2024-10-15', 'Cheque',        'CHQ-AXIS-45678'),
(3, 5, 2000000, '2024-11-10', 'Bank Transfer', 'ICICI-TXN-002-NOV24'),
(4, 6, 4000000, '2024-09-01', 'Bank Transfer', 'SBI-TXN-003-SEP24'),
(4, 7, 3100000, '2024-10-01', 'UPI',           'UPI-9911004-OCT24'),
(5, 8, 5000000, '2024-11-20', 'Bank Transfer', 'HDFC-TXN-004-NOV24'),
(6, 9,  700000, '2024-12-01', 'Cash',          'CASH-RCP-001'),
(7,10, 2500000, '2024-10-20', 'Cheque',        'CHQ-KOTAK-78901'),
(9, NULL,500000,'2024-09-15', 'UPI',           'UPI-9911009-SEP24'),
(10,NULL,600000,'2024-12-05', 'Cash',          'CASH-RCP-002');
GO

-- ─── 19. Documents ───
INSERT INTO Documents (EntityType, EntityId, FileName, FilePath, DocumentType, UploadDate) VALUES
('Project', 1, 'skyline_blueprint_v1.pdf',   '/uploads/blueprints/skyline_blueprint_v1.pdf',   'Blueprint',  '2024-01-16'),
('Project', 2, 'green_valley_plan.pdf',      '/uploads/blueprints/green_valley_plan.pdf',       'Blueprint',  '2023-09-05'),
('Site',    1, 'site_photo_blockA_001.jpg',  '/uploads/sitephotos/site_photo_blockA_001.jpg',   'SitePhoto',  '2024-11-01'),
('Site',    3, 'tower1_excavation.jpg',      '/uploads/sitephotos/tower1_excavation.jpg',       'SitePhoto',  '2024-11-02'),
('Booking', 1, 'agreement_abhishek.pdf',     '/uploads/misc/agreement_abhishek.pdf',            'Agreement',  '2024-11-01'),
('Booking', 2, 'agreement_priya.pdf',        '/uploads/misc/agreement_priya.pdf',               'Agreement',  '2024-10-15'),
('Project', 5, 'bkc_structural_design.pdf',  '/uploads/blueprints/bkc_structural_design.pdf',   'Blueprint',  '2024-05-05'),
('Site',    5, 'podium_progress_nov.jpg',    '/uploads/sitephotos/podium_progress_nov.jpg',     'SitePhoto',  '2024-11-15'),
('Booking', 4, 'invoice_rohit_flat.pdf',     '/uploads/invoices/invoice_rohit_flat.pdf',        'Invoice',    '2024-09-15'),
('Project', 9, 'techhub_approval.pdf',       '/uploads/misc/techhub_approval.pdf',              'Approval',   '2024-08-10');
GO

PRINT '✅ All seed data inserted successfully!';
GO
