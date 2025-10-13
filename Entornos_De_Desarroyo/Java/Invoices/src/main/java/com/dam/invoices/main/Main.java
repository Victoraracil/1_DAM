package com.dam.invoices.main;

import com.dam.invoices.types.Invoice;
import com.dam.invoices.types.InvoiceCounter;
import com.dam.invoices.types.InvoiceFactory;
import com.dam.invoices.types.InvoiceType;

/**
 * Create a new project called Invoices with the packages
 * invoices. Types for the invoice types, and invoices. Main
 * with the main class.
 * Implement the classes of the invoices example above,
 * and add a new type of invoice with a super-reduced VAT (4%)
 *
 * Add the InvoiceCounter class to the Invoices project started in previous exercises.
 * Make the appropriate changes to automatically increase
 * the invoice counter as soon as we instantiate a new invoice from InvoiceFactory,
 * so we don't need to increase it manually from the main method,
 * as we did in previous example.
 */

public class Main
{
    public static void main(String[]args){

        InvoiceCounter counter = InvoiceCounter.getInvoiceCounter();
        Invoice myInvoice = InvoiceFactory.getInvoice(InvoiceType.NORMAL);
        Invoice myInvoiceRed = InvoiceFactory.getInvoice(InvoiceType.REDUCED);

        myInvoice.setId(1);
        myInvoice.setAmount(1000);

        myInvoiceRed.setId(2);
        myInvoiceRed.setAmount(500);

        System.out.println(myInvoice.getAmountVAT());
        System.out.println(myInvoiceRed.getAmountVAT());

        myInvoice.setId(counter.getCounter());
        myInvoice.setAmount(1000);

        myInvoiceRed.setId(counter.getCounter());
        myInvoiceRed.setAmount(500);

        System.out.println(myInvoice.getAmountVAT());
        System.out.println(myInvoiceRed.getAmountVAT());
    }
}