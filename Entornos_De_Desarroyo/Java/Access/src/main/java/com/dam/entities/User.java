package com.dam.entities;
/*
    user parameter must start with a letter.
    user parameter must have a length between 7 and 10 characters.
    Password must have a minimum length of 10 characters, and it must have at least one letter and one number.

*/

public class User {
    String name;
    String password;

    public User(){}
    public User(String name, String password){
        this.name = name;
        this.password = password;
    }
    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    @Override
    public String toString() {
        return "name='" + name + '\'' + ", password='" + password + '\'';
    }
}
