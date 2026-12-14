package com.dam.Entities;

public class Author {
    private String name;
    private int yearBirth;
    private List<Book> books;

    public Author(String name, int yearBirth) {
        this.name = name;
        this.yearBirth = yearBirth;
        this.books = new ArrayList<>();
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getYearBirth() {
        return yearBirth;
    }

    public void setYearBirth(int yearBirth) {
        this.yearBirth = yearBirth;
    }

    public List<Book> getBooks() {
        return books;
    }

    public void addBook(Book book) {
        if (!books.contains(book)) {
            books.add(book);
            book.setAuthor(this);
        }
    }
}
