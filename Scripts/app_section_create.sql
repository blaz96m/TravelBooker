CREATE TABLE app_section 
(
id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
name varchar(300) NOT NULL unique,
date_created timestamptz DEFAULT now() NOT NULL,
date_updated timestamptz DEFAULT now() NOT NULL
)

INSERT INTO app_section(name)
VALUES 
('listing'),
('user_account')