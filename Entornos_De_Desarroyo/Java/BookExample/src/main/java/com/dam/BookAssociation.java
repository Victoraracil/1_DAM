package com.dam;

import com.dam.Entities.Author;
import com.dam.Entities.Book;

public class BookAssociation {
    public static void main(String[] args) {
        Author tolkien = new Author("J.R.R. Tolkien", 1892);

        Book lotr = new Book("The Lord of the Rings", 850, 13.50, tolkien);
        Book hobbit = new Book("The Hobbit", 310, 10.99, tolkien);

        System.out.println("Author: " + tolkien.getName());
        System.out.println("Books by " + tolkien.getName() + ":");
        for (Book book : tolkien.getBooks()) {
            System.out.println("- " + book.getTitle());
        }
    }
}