package com.dam.entities;

import com.dam.main.Main;

public class InvoiceFactory
{
    public static Invoice getInvoice(InvoiceType type)
    {
        if (type == InvoiceType.NORMAL)
        {
            return new InvoiceVAT();
        } else if (type == InvoiceType.REDUCED) {
            return new InvoiceVATReduced();
        } else {
            return null;
        }
    }
}

