CREATE TABLE user_account_login_role 
(
user_account_login_id bigint NOT NULL,
user_account_role_id bigint NOT NULL,
date_created timestamptz DEFAULT now() NOT null
)