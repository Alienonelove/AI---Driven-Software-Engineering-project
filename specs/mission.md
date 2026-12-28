# Mission

HelpHub is a simple customer support desk for a made-up laptop company.
Customers report problems and find answers. The support team handles every
problem in one place.

It is the IT 502 course project, due on 10 January 2027.

## Who it is for

- **Customer:** registers publicly, creates tickets, and sees and comments on
  only their own tickets. Reads published help articles and uses Ask.
- **Agent:** sees and handles all tickets, and writes help articles.
- **Admin:** does everything an agent can, and also manages users, roles and tags.

Public registration always creates a customer. Only an admin can change a role.

## What we build

- **Accounts:** register, log in and log out, with access based on role.
- **Tickets:** create, read, update and delete, with comments and tags.
  - Status: Open, In progress, Resolved, Closed.
  - Priority: Low, Normal, High, Urgent.
  - At most one assigned agent.
- **Help articles:** create, read, update and delete, with tags. An article is
  a draft or published. Customers see only published articles.
- **Urgent alerts:** n8n sends a Telegram message to the team when a ticket is
  created as Urgent or raised to Urgent.
- **MCP server:** an AI agent can search, create and update tickets.
- **Ask:** answers a question from published help articles and shows which
  articles it used. If the articles do not contain the answer, it says so.

## Out of scope

- Payments
- Mobile app
- Live chat
- File attachments
- Email notifications and password reset by email
- Using tickets or comments as Ask sources, because that could show one
  customer's data to another

## Success

- A visitor can use every feature above at the live URL, and the MCP tools work
  from an agent.
- Every course requirement is met through merged pull requests.
- Someone new can run the project by following the README.
