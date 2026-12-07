CREATE DATABASE IF NOT EXISTS helpdesk_db;
USE helpdesk_db;

-- 1. Users Table
CREATE TABLE users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(120) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    department VARCHAR(100) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'Requester',
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. Ticket Categories Table
CREATE TABLE ticket_categories (
    category_id INT AUTO_INCREMENT PRIMARY KEY,
    category_name VARCHAR(80) NOT NULL UNIQUE,
    description VARCHAR(255),
    sla_hours INT NOT NULL DEFAULT 24
);

-- 3. IT Personnel Table
CREATE TABLE it_personnel (
    technician_id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL UNIQUE,
    specialization VARCHAR(100) NOT NULL,
    availability_status VARCHAR(20) NOT NULL DEFAULT 'Available',
    max_active_tickets INT NOT NULL DEFAULT 5,
    CONSTRAINT fk_tech_user FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE
);

-- 4. Support Tickets Table
CREATE TABLE support_tickets (
    ticket_id INT AUTO_INCREMENT PRIMARY KEY,
    ticket_number VARCHAR(30) NOT NULL UNIQUE,
    user_id INT NOT NULL,
    category_id INT NOT NULL,
    assigned_technician_id INT NULL,
    subject VARCHAR(180) NOT NULL,
    description TEXT NOT NULL,
    priority VARCHAR(20) NOT NULL DEFAULT 'Medium',
    status VARCHAR(20) NOT NULL DEFAULT 'Open',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    resolved_at DATETIME NULL,
    CONSTRAINT fk_ticket_user FOREIGN KEY (user_id) REFERENCES users(user_id),
    CONSTRAINT fk_ticket_category FOREIGN KEY (category_id) REFERENCES ticket_categories(category_id),
    CONSTRAINT fk_ticket_tech FOREIGN KEY (assigned_technician_id) REFERENCES it_personnel(technician_id)
);

-- 5. Ticket Updates Table
CREATE TABLE ticket_updates (
    update_id INT AUTO_INCREMENT PRIMARY KEY,
    ticket_id INT NOT NULL,
    author_user_id INT NOT NULL,
    update_type VARCHAR(30) NOT NULL,
    notes TEXT NOT NULL,
    is_internal_note BOOLEAN NOT NULL DEFAULT FALSE,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_update_ticket FOREIGN KEY (ticket_id) REFERENCES support_tickets(ticket_id) ON DELETE CASCADE,
    CONSTRAINT fk_update_author FOREIGN KEY (author_user_id) REFERENCES users(user_id)
);

-- ==========================================
-- SAMPLE DATA
-- ==========================================

INSERT INTO users (full_name, email, password_hash, department, role) VALUES
('Admin Manager', 'admin@helpdesk.local', 'Admin@123', 'IT Operations', 'Admin'),
('Alex Rivera', 'alex.tech@helpdesk.local', 'Tech@123', 'IT Support', 'Technician'),
('Sarah Jenkins', 'sarah.tech@helpdesk.local', 'Tech@123', 'Network Engineering', 'Technician'),
('Marcus Chen', 'marcus.chen@company.local', 'User@123', 'Accounting', 'Requester'),
('Elena Gomez', 'elena.gomez@company.local', 'User@123', 'Human Resources', 'Requester');

INSERT INTO ticket_categories (category_name, description, sla_hours) VALUES
('Hardware', 'Laptops, monitors, docking stations, and peripherals', 24),
('Software', 'Application crashes, license requests, and OS updates', 12),
('Network & VPN', 'Wi-Fi connectivity, VPN access, and internal network issues', 8),
('Account & Access', 'Password resets, email lockouts, and permission changes', 4);

INSERT INTO it_personnel (user_id, specialization, availability_status, max_active_tickets) VALUES
(2, 'Hardware & Desktop Support', 'Available', 5),
(3, 'Network & Security Systems', 'Available', 4);

INSERT INTO support_tickets (ticket_number, user_id, category_id, assigned_technician_id, subject, description, priority, status) VALUES
('TCK-2026-001', 4, 3, 2, 'Cannot connect to office VPN from home', 'Getting a timeout error on Cisco AnyConnect since this morning.', 'High', 'In Progress'),
('TCK-2026-002', 5, 1, 1, 'Second monitor flickering intermittently', 'HDMI connection drops every few minutes on workstation HR-04.', 'Medium', 'Open'),
('TCK-2026-003', 4, 4, 1, 'Need access to Q4 Payroll shared folder', 'Manager approved read/write access for the upcoming audit.', 'Low', 'Resolved');

INSERT INTO ticket_updates (ticket_id, author_user_id, update_type, notes, is_internal_note) VALUES
(1, 3, 'Diagnosis', 'Checked VPN gateway logs; user certificate expired. Issuing renewal.', FALSE),
(1, 3, 'Internal Note', 'Verified Active Directory group membership before pushing cert.', TRUE),
(3, 2, 'Resolution', 'Added Marcus Chen to the Payroll_RW security group and confirmed access.', FALSE);