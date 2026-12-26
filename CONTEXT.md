# DarElkotb

An online bookstore that sells printed books on any subject, paid for in cash when they are delivered.

## Language

### Catalogue

**Book**:
One printed edition from one Publisher, with its own price and Stock. The same work issued by two Publishers is two Books.
_Avoid_: Work, title, product

**Publication Date**:
When this edition was published, not when the work was written.
_Avoid_: Writing date

**Author**:
A person who wrote a Book, alone or with others. Every Book has at least one Author; a translator is not an Author.
_Avoid_: Writer

**Publisher**:
The publishing house that issued a Book.
_Avoid_: Series, imprint

**Category**:
The one subject a Book is filed under.
_Avoid_: Genre, tag, section

**Stock**:
The number of copies of a Book still available to order.
_Avoid_: Inventory, quantity

**Out of Stock**:
A Book with no copies left. Shoppers still see it but can't add it to a Cart.
_Avoid_: Unavailable, withdrawn

**Withdrawn Book**:
A Book the store no longer sells. Shoppers can't find it, but past Orders still show it.
_Avoid_: Deleted book, archived book

### People

**Visitor**:
Someone browsing without signing in. A Visitor has no Cart and can't place an Order.
_Avoid_: Guest, anonymous user

**Customer**:
A person with an account who can fill a Cart and place Orders.
_Avoid_: User, buyer, client

**Admin**:
A person who manages the catalogue and moves Orders forward. An Admin is not a Customer and can't buy.
_Avoid_: Manager, staff

### Ordering

**Cart**:
The Books a Customer is considering, always at current prices. It reserves no Stock.
_Avoid_: Basket, bag

**Order**:
A Customer's confirmed purchase. It takes its copies out of Stock and keeps the prices from the moment it was confirmed.
_Avoid_: Purchase, transaction

**Pending**:
An Order that is confirmed but not yet sent out.
_Avoid_: New, processing

**Shipped**:
An Order on its way to the Customer.
_Avoid_: Sent, dispatched

**Delivered**:
An Order the Customer has received and paid for. This is final.
_Avoid_: Completed, paid

**Cancelled**:
An Order that will not be fulfilled, including one refused at the door. Its copies return to Stock.
_Avoid_: Rejected, returned

**Delivery Details**:
The recipient's name, phone number, governorate and address, given separately for each Order.
_Avoid_: Customer address, profile address

**Shipping Fee**:
The flat amount added to every Order, kept as it was when the Order was confirmed.
_Avoid_: Delivery cost, postage

**Cash on Delivery**:
The only way to pay: the Customer hands over cash when the Order arrives.
_Avoid_: Online payment, card payment
