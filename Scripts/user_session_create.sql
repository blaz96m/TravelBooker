
CREATE TABLE public.user_session (
	id int8 GENERATED ALWAYS AS IDENTITY( INCREMENT BY 1 MINVALUE 1 MAXVALUE 9223372036854775807 START 1 CACHE 1 NO CYCLE) NOT NULL,
	ip inet NULL,
	device text NULL,
	user_account_login_id int8 NOT NULL,
	date_created timestamptz DEFAULT now() NOT NULL,
	date_updated timestamptz DEFAULT now() NOT null,
	CONSTRAINT user_session_pkey PRIMARY KEY (id),
	CONSTRAINT fk_user_account_login_id FOREIGN KEY (user_account_login_id) REFERENCES public.user_account_login(id) ON DELETE CASCADE
);