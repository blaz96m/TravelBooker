CREATE TABLE user_account_login_role 
(
user_account_login_id bigint NOT NULL,
user_account_role_id bigint NOT NULL,
date_created timestamptz DEFAULT now() NOT NULL,

PRIMARY KEY (user_account_login_id, user_account_role_id),

CONSTRAINT fk_user_account_login
FOREIGN KEY(user_account_login_id)
REFERENCES user_account_login(id),

CONSTRAINT fk_user_account_role
FOREIGN KEY(user_account_role_id)
REFERENCES user_account_role(id)
)