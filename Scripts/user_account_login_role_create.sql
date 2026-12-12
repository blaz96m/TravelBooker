CREATE TABLE public.user_account_login_role (
	user_account_login_id int8 NOT NULL,
	user_account_role_id int8 NOT NULL,
	date_created timestamptz DEFAULT now() NOT NULL,
	date_updated timestamptz DEFAULT now() NOT NULL,
	CONSTRAINT user_account_login_role_pkey PRIMARY KEY (user_account_login_id, user_account_role_id),
	CONSTRAINT fk_user_account_login FOREIGN KEY (user_account_login_id) REFERENCES public.user_account_login(id),
	CONSTRAINT fk_user_account_role FOREIGN KEY (user_account_role_id) REFERENCES lookup.user_account_role(id)
);