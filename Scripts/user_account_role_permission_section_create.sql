CREATE TABLE lookup.user_account_role_permission_section (
	user_account_role_id int8 NOT NULL,
	user_account_permission_id int8 NOT NULL,
	app_section_id int8 NOT NULL,
	date_created timestamptz DEFAULT now() NOT NULL,
	date_updated timestamptz DEFAULT now() NOT NULL,
	CONSTRAINT user_account_role_permission_section_pkey PRIMARY KEY (user_account_role_id, user_account_permission_id, app_section_id)
);
