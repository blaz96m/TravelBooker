CREATE TABLE user_account_permission
(
id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
name varchar(150) UNIQUE NOT NULL,
description varchar(300),
date_created timestamptz DEFAULT now() NOT NULL,
date_updated timestamptz DEFAULT now() NOT NULL 
)
