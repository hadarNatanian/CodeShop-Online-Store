-- קטגוריות
INSERT INTO Categories (CategoryName) VALUES
(N'JavaScript'),
(N'C#'),
(N'Python'),
(N'SQL'),
(N'Pseudocode');

-- חברות (ספקי קוד)
INSERT INTO Companies (CompanyName) VALUES
(N'CodeLab'),
(N'DevTools'),
(N'SmartFunctions'),
(N'LogicWorks');

-- מוצרים (קטעי קוד / פונקציות)
INSERT INTO Products (ProductName, CategoryID, CompanyID, Description, Price, Image)
VALUES
(N'Average Calculator', 1, 1, N'פונקציה שמחשבת ממוצע ממערך מספרים', 15.00, N'avg_calc.png'),
(N'Palindrome Checker', 1, 2, N'בודקת אם מחרוזת היא פלינדרום', 12.50, N'palindrome.png'),
(N'Leap Year Detector', 2, 3, N'בודקת אם שנה היא מעוברת', 10.00, N'leapyear.png'),
(N'Sum of Digits', 2, 4, N'מחזירה את סכום הספרות של מספר נתון', 8.00, N'sumdigits.png'),
(N'Longest Word Finder', 3, 1, N'מוצאת את המילה הארוכה ביותר במשפט', 13.50, N'longestword.png'),
(N'Top 5 Salaries Query', 4, 2, N'SQL שמחזירה את חמשת המשכורות הגבוהות ביותר', 9.90, N'topsalaries.png'),
(N'Bubble Sort', 5, 1, N'קטע פסודו קוד למיון פשוט', 11.50, N'bubblesort.png'),
(N'Binary Search', 5, 2, N'קטע פסודו קוד לחיפוש בינארי', 13.00, N'binarysearch.png'),
(N'Find Max', 5, 3, N'קטע פסודו קוד למציאת המספר הגדול ביותר במערך', 9.00, N'findmax.png'),
(N'Count Occurrences', 5, 4, N'קטע פסודו קוד לספירת הופעות של ערך', 10.50, N'countoccurrences.png');

-- לקוחות
INSERT INTO Customers (CustomerName, Phone, Email, BirthDate)
VALUES
(N'דניאל לוי', N'052-1234567', N'daniel@example.com', '2002-04-15'),
(N'יעל כהן', N'053-9876543', N'yael@example.com', '2001-09-22'),
(N'איתי רון', N'054-2223334', N'itai@example.com', '2003-12-03');

-- קניות
INSERT INTO Purchases (CustomerID, PurchaseDate, TotalAmount, Note)
VALUES
(1, GETDATE(), 0, N'קנייה ראשונה'),
(2, GETDATE(), 0, N'רכישה של פונקציות JS'),
(3, GETDATE(), 0, N'הזמנה לבדיקה');

-- פרטי קנייה
INSERT INTO PurchaseDetails (PurchaseID, ProductID, Quantity)
VALUES
(1, 1, 1),
(1, 3, 1),
(2, 2, 2),
(2, 5, 1),
(3, 6, 3);

--עדכון תמונות
UPDATE p
SET p.Image = c.CompanyName + '-Logo.png'
FROM Products p
JOIN Companies c ON p.CompanyID = c.CompanyID;


--הוספת מוצרים
INSERT INTO Products (ProductName, CategoryID, CompanyID, Description, Price)
VALUES
-- JavaScript
(N'Async Data Pipeline', 1, 1,
 N'מודול שמבצע צנרת נתונים אסינכרונית עם טיפול בשגיאות ו-Streams',
 49.90),

(N'Virtual DOM Renderer', 1, 2,
 N'מנוע רינדור שמחשב שינויים בין עצי DOM ומעדכן רק מה שצריך',
 59.00),

-- C#
(N'Dependency Injection Container', 2, 3,
 N'מכולת DI עם תמיכה בסקופים, lifecycle hooks ו-Auto Registration',
 72.00),

(N'Advanced Encryption Utility', 2, 4,
 N'מחלקת הצפנה מתקדמת הכוללת AES-256, חתימה דיגיטלית ו-Key Rotation',
 85.50),

-- Python
(N'Machine Learning Classifier', 3, 1,
 N'מחלקת ML לבניית מודלי סיווג בעזרת Gradient Descent',
 93.90),

(N'Automated Web Scraper', 3, 2,
 N'סקרייפר אסינכרוני עם parsing חכם והתמודדות עם אתרי Anti-Bot',
 64.00),

-- SQL
(N'Complex Reports Generator', 4, 3,
 N'סט שאילתות ליצירת דוחות מורכבים עם window functions ו-CTE מקוננים',
 55.50),

(N'Inventory Sync Procedure', 4, 4,
 N'פרוצדורה לניהול מלאי כולל טרנזקציות ו-deadlock prevention',
 78.00),

-- פסאודו קוד
(N'A* Pathfinding Algorithm', 5, 1,
 N'פסאודו קוד מלא לאלגוריתם A* עם heuristic tuning',
 44.00),

(N'Dynamic Programming Optimizer', 5, 2,
 N'תבנית לפתרון בעיות DP כולל Memoization ו-Reconstruction',
 39.90);
 --תמונות
 UPDATE p
SET p.Image = c.CompanyName + '-Logo.png'
FROM Products p
JOIN Companies c ON p.CompanyID = c.CompanyID;