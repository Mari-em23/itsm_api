**Business understanding and requirements**

1. Business context 

A company with dozens of employees.
When an employee encounter a problem, they report it through different communication channels; emails, phone calls or messages.
Eventually, the IT department struggles to keep track of all of these requests.
This is where my platform comes in.
The objective is to provide centralized solution for managing IT incidents, facilitating their assignment and tracking their progress.

2. Main workflow :
What should happen from the moment they submit the incident until it is resolved?
 
 * The employee submits an incident with a title, description and category.
 * The administrator receives the incident, its details are displayed on a dashboard.
 * The administrator can inspect each request, each technician and their assigned requests and assign each coming incident to a technician.
 * The administrator defines the incident's priority and the time by which it should be resolved (resolution deadline).
 * Once the technician starts working on the incident, they change the status from Pending to Ongoing.
 * When the problem is resolved, the technician changes the incident's status to Done.
 * Administrator can change the assigned technician.
 * Administrator can change the resolution deadline.
 * Administrator can  cancel incidents.
 * Administrator can delete (archive) incidents. 
 * The employee can request an incident reopening.
 * Administrator either accept and assign a technician or decline the request.
 * On accept, the corresponding incident status go from Done back to Pending.

3. Additional requirements

Incident information : 

- Unique ticket reference.
- Title and description.
- Employee who submitted it.
- Submission date.
- Category.
- Priority.
- Assigned technician.
- Resolution deadline.
- Current status.
- Resolution description.
- Resolution date.

Activity tracking :

- Who created the incident ?
- Who assigned or reassigned it ?
- Who changed its priority ?
- Who changed its status ?
- Who cancelled or archived the incident?
- Who restored the incident ?
- Who request an incident reopening ?
- Who accepted an incident reopening request ?
- Who rejected a reopening request?
- When did each action happen ?
- Previous and new values when relevant (for example, priority changed from Medium to High).

Access control and business rules :

1. Only administrators can create users, assign their roles and activate or deactivate them.
2. Deactivated users cannot log in.
3. Incidents can only be assigned to active technicians.
4. Employees can only view their own incidents.
5. Technicians can view and change status of their assigned incidents.
6. Technicians can only go Pending → Ongoing → Done.
7. Administrators can view and manage all incidents.
8. Only administrators can assign or reassign technicians.
9. Only for Pending or Ongoing incidents administrator can assign a technician.
10. Only administrator can cancel incidents.
11. Only administrator can change incident's priority.
12. Only administrator can change resolution deadline.
13. Deleting an incident should initially mean archiving it (soft deletion), preserving its history.
14. Only Done incidents can be reopened, changing the status to Pending.
15. Only the employee who submitted the incident can request a reopening with a required reason.
16. The resolution description and date are cleared on reopen, after being logged.
17. Only Pending and Ongoing incidents can be cancelled.
18. Both Done and Cancelled incidents can be archived.
19. Archived incidents become read-only and disappear from the active list.
20. An incident cannot be marked as Done without a resolution description.
21. An incident can have only one pending reopening request at a time, but it can have multiple requests throughout its lifetime.
22. Only administrators can approve or reject reopening requests.
23. Rejection reason field is required when an administrator rejects a reopening request.
24. Archived incidents cannot receive reopening requests.
25. Only administrators can restore archived incidents.
26. Restoring an incident preserves its original information and activity history.
27. The incident returns to its previous status when restored.
28. Administrators cannot deactivate technicians with Pending or Ongoing incidents, so the incidents should be reassigned before deactivating the technician.