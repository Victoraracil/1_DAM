package com.dam.Entities;

public class Book {
    private String title;
    private int numPages;
    private double price;
    private Author author;

    public Book(String title, int numPages, double price, Author author) {
        this.title = title;
        this.numPages = numPages;
        this.price = price;
        this.setAuthor(author);
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public int getNumPages() {
        return numPages;
    }

    public void setNumPages(int numPages) {
        this.numPages = numPages;
    }

    public double getPrice() {
        return price;
    }

    public void setPrice(double price) {
        this.price = price;
    }

    public Author getAuthor() {
        return author;
    }

    public void setAuthor(Author author) {
        this.author = author;
        if (author != null && !author.getBooks().contains(this)) {
            author.addBook(this);
        }
    }
}