package com.dam.entities;

import java.util.Objects;

/**
 * Create a new project called Access.
 * Implement class called Access with a method called validUser
 * (String user,String pass) that returns true if user is valid and false if it is not.
 * In order for a user to be valid, it must meet the following conditions:
 * <p>
 *     user parameter must start with a letter.
 *     user parameter must have a length between 7 and 10 characters.
 *     Password must have a minimum length of 10 characters, and it must have at least
 *     one letter and one number.
 * <p>
 * Design the test cases using the technique of the equivalent partition,
 * and then implement these test cases with JUnit.
 */

public class Access {
    public static boolean validUser(String name, String password){
        if (!(Objects.equals(name, "^\\[a-zA-Z]\\w{7-9}$"))){
            return false;
        }
        if (!(Objects.equals(password, "^(?=.*[a-zA-Z])(?=.*\\d).{10,}$"))){
            return false;
        }
        return true;

    }
}
