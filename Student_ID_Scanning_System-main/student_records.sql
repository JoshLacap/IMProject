DROP DATABASE IF EXISTS student_records;

CREATE DATABASE student_records;
USE student_records;

-- 1. Create students table
CREATE TABLE students (
    qr_id INT PRIMARY KEY,
    barcode_id VARCHAR(50) UNIQUE,  
    rfid VARCHAR(50) UNIQUE,
    full_name VARCHAR(100) NOT NULL,
    course ENUM('BSIT', 'BSIS', 'BSCS', 'BSCPE'),
    year_level ENUM('1st Year', '2nd Year', '3rd Year', '4th Year'),
    section ENUM('IT-A', 'IT-B', 'IT-C', 'IT-D', 'IT-E'),
    std_status ENUM('Regular', 'Irregular'),
    email VARCHAR(100) NOT NULL,
    phone_number VARCHAR(20) NOT NULL,
    address TEXT NOT NULL,
    photo_path VARCHAR(255)
);

-- 2. Create reports table
CREATE TABLE reports (
    report_id INT PRIMARY KEY AUTO_INCREMENT,
    report_date DATE,
    report_time TIME,
    scan_type ENUM('Barcode', 'QR Code', 'RFID'),
    qr_id INT,
    std_status ENUM('Regular', 'Irregular'),
    FOREIGN KEY (qr_id) REFERENCES students(qr_id)
);

-- 3. Insert student records in students table
INSERT INTO students (qr_id, barcode_id, rfid, full_name, course, year_level, section, std_status, email, phone_number, address, photo_path)
VALUES 
    (2300570, '18110390', '2300570', 'Tenorio, Lloyd Robie', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'tenorio@gmail.com', '09123456789', 'PULO', 'tenorio.png'),
    (2300527, '18110391', '2300527', 'Pelayo, John Dexter', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'pelayo@gmail.com', '09123456789', 'SAN ISIDRO', 'pelayo.png'),
    (2300505, '18110392', '2300505', 'Mollejon, Israel', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'mollejon@gmail.com', '09123456789', 'DITA', 'mollejon.png'),
    (2300532, '18110393', '2300532', 'Remedio, Elder', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'remedio@gmail.com', '09123456789', 'BANAY-BANAY', 'remedio.png'),
    (2300489, '18110394', '2300489', 'Lacap, Paolo Josiah', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'lacap@gmail.com', '09123456789', 'SALA', 'lacap.png'),
    (2300496, '18110395', '2300496', 'Laderas, Jan Brian', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'laderas@gmail.com', '09123456789', 'MAMATID', 'laderas.png'),
    (2300553, '18110396', '2300553', 'Moro, Edward Justine', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'moro@gmail.com', '09123456789', 'MAMATID', 'moro.png'),
    (2300567, '18110397', '2300567', 'Pamintuan, Josh Russelle', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'pamintuan@gmail.com', '09123456789', 'BANAY-BANAY', 'pamintuan.png'),
    (2300513, '18110398', '2300513', 'Panganiban, Prince Paolo', 'BSIT', '3rd Year', 'IT-D', 'Regular', 'panganiban@gmail.com', '09123456789', 'MAMATID', 'panganiban.png'),
    (2300467, '18110399', '2300467', 'Bernal, Paul Vincent', 'BSIT', '3rd Year', 'IT-D', 'Irregular', 'bernal@gmail.com', '09123456789', 'BANAY-BANAY', 'bernal.png');

-- 4. Insert records into reports table
-- Note: The qr_id MUST exist in the students table above for this to work.
INSERT INTO reports (report_date, report_time, scan_type, qr_id, std_status)
VALUES 
    (CURDATE(), CURTIME(), 'QR Code', 2300570, 'Regular'),   -- Tenorio
    (CURDATE(), CURTIME(), 'RFID', 2300527, 'Regular'),      -- Pelayo
    (CURDATE(), CURTIME(), 'Barcode', 2300505, 'Regular'),   -- Mollejon
    (CURDATE(), CURTIME(), 'QR Code', 2300467, 'Irregular'), -- Bernal (Irregular student)
    (CURDATE(), CURTIME(), 'RFID', 2300567, 'Regular');      -- Pamintuan

-- 5. View all records

-- View Students Table
SELECT * FROM students;

-- View Reports Table
SELECT * FROM reports;

-- View Joined Data (Shows Student Name + Report Time)
SELECT 
    r.report_id,
    s.full_name,
    s.section,
    r.scan_type,
    r.report_time,
    r.std_status
FROM reports r
JOIN students s ON r.qr_id = s.qr_id;