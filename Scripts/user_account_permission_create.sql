CREATE TABLE lookup.user_account_permission (
	id int8 GENERATED ALWAYS AS IDENTITY( INCREMENT BY 1 MINVALUE 1 MAXVALUE 9223372036854775807 START 1 CACHE 1 NO CYCLE) NOT NULL,
	"name" varchar(150) NOT NULL,
	description varchar(300) NULL,
	date_created timestamptz DEFAULT now() NOT NULL,
	date_updated timestamptz DEFAULT now() NOT NULL,
	abrv text NOT NULL,
	CONSTRAINT user_account_permission_abrv_key UNIQUE (abrv),
	CONSTRAINT user_account_permission_pkey PRIMARY KEY (id)
);