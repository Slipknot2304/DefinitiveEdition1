create database Midatabase;
use Midatabase;
create table users(
	id int NOT NULL AUTO_INCREMENT,
    name varchar(45),
    password varchar(255),
    email varchar(45),
	nickname varchar(45),
    primary key (id)
);