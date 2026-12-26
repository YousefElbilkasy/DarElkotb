# Sell printed books, paid for in cash on delivery

DarElkotb began as a book catalogue that called itself a digital library while showing prices and a cart button with nothing behind it. We decided it is a store that sells printed books, paid for only in cash on delivery. It is a learning and portfolio project, and this puts the effort into orders and stock instead of payment gateways and file protection.

## Considered Options

- **Digital books (PDF / EPUB)**: rejected because it needs file protection and distribution rights.
- **Catalogue without sales**: the quickest to finish, but it is mostly CRUD and leaves little business logic to learn from.
- **Free online library**: rejected because it needs the right to distribute every book, and prices would mean nothing.

## Consequences

- An order needs no separate payment status: a delivered order is a paid order.
- A customer can refuse to pay at the door, so a shipped order can still be cancelled and its copies returned to stock.
- Adding online payment later would mean giving payment its own state.
