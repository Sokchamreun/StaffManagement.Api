-- Initialize the Staff Management database
CREATE DATABASE IF NOT EXISTS "staff-management";

-- Create application user (optional)
DO
$$
BEGIN
   IF NOT EXISTS (SELECT FROM pg_catalog.pg_user WHERE usename = 'staffuser') THEN
      CREATE USER staffuser WITH PASSWORD 'staffpass';
   END IF;
END
$$;

-- Grant permissions
GRANT ALL PRIVILEGES ON DATABASE "staff-management" TO staffuser;

-- Connect to the database
\c "staff-management";

-- Create extensions if needed
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Create initial schema (XPO will handle table creation)
-- This is just for any custom functions or procedures you might need

-- Example: Create a function for audit logging
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
   NEW.dt_update = NOW();
   RETURN NEW;
END;
$$ language 'plpgsql';

-- Create development test data (optional)
-- You can add initial data here for development purposes