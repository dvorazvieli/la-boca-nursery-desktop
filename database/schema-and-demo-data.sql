SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[WishPage](
	[pageKode] [int] NOT NULL,
	[picture] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[status] [bit] NOT NULL,
 CONSTRAINT [PK_WishPage] PRIMARY KEY CLUSTERED 
(
	[pageKode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[Customers](
	[customerID] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[name] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[lastname] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[phonenunber] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[mail] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[status] [bit] NOT NULL,
 CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED 
(
	[customerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[Cities](
	[Id] [int] NOT NULL,
	[name] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[status] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[Categories](
	[Id] [int] NOT NULL,
	[name] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[status] [bit] NOT NULL,
 CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[Pass](
	[Id] [int] NOT NULL,
	[pass1] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[status] [bit] NOT NULL,
 CONSTRAINT [PK_Pass] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[Products](
	[IdProduct] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[picture] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[price] [float] NOT NULL,
	[stock] [int] NOT NULL,
	[category] [int] NOT NULL,
	[status] [bit] NOT NULL,
 CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED 
(
	[IdProduct] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[Order](
	[orderNum] [int] NOT NULL,
	[customerID] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[sendingAdress] [nvarchar](50) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[IsWish] [bit] NOT NULL,
	[wishPage] [int] NOT NULL,
	[text] [nvarchar](max) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[price] [float] NOT NULL,
	[dateOfOrder] [datetime] NOT NULL,
	[dateOfSending] [datetime] NOT NULL,
	[status] [bit] NOT NULL,
	[city] [int] NOT NULL,
 CONSTRAINT [PK_Order] PRIMARY KEY CLUSTERED 
(
	[orderNum] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[ProductsInOrder](
	[productKode] [int] NOT NULL,
	[orderNum] [int] NOT NULL,
	[productNumInOrder] [int] NOT NULL,
	[amount] [int] NOT NULL,
	[includedPrice] [float] NOT NULL,
 CONSTRAINT [PK_ProductsInOrder] PRIMARY KEY CLUSTERED 
(
	[productNumInOrder] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (1, N'images (4).jpeg', 1)
INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (2, N'download (3).jpeg', 1)
INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (3, N'images (2).jpeg', 0)
INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (4, N'download (6).jpeg', 0)
INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (5, N'images.jpeg', 0)
INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (6, N'images (3).jpeg', 1)
INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (7, N'download.jpeg', 0)
INSERT [dbo].[WishPage] ([pageKode], [picture], [status]) VALUES (8, N'download (1).jpeg', 0)
INSERT [dbo].[Customers] ([customerID], [name], [lastname], [phonenunber], [mail], [status]) VALUES (N'000000018', N'שרה', N'כהן', N'0500000001', N'sara@example.com', 1)
INSERT [dbo].[Customers] ([customerID], [name], [lastname], [phonenunber], [mail], [status]) VALUES (N'000000026', N'רחל', N'לוי', N'0500000002', N'rachel@example.com', 1)
INSERT [dbo].[Customers] ([customerID], [name], [lastname], [phonenunber], [mail], [status]) VALUES (N'000000034', N'לאה', N'מזרחי', N'0500000003', N'leah@example.com', 1)
INSERT [dbo].[Customers] ([customerID], [name], [lastname], [phonenunber], [mail], [status]) VALUES (N'000000042', N'מרים', N'פרץ', N'0500000004', N'miriam@example.com', 1)
INSERT [dbo].[Cities] ([Id], [name], [status]) VALUES (1, N'אלעד', 1)
INSERT [dbo].[Cities] ([Id], [name], [status]) VALUES (2, N'ירושלים', 1)
INSERT [dbo].[Cities] ([Id], [name], [status]) VALUES (3, N'בית שמש', 1)
INSERT [dbo].[Cities] ([Id], [name], [status]) VALUES (4, N'בני ברק', 0)
INSERT [dbo].[Categories] ([Id], [name], [status]) VALUES (1, N'זרים', 1)
INSERT [dbo].[Categories] ([Id], [name], [status]) VALUES (2, N'צמחים', 1)
INSERT [dbo].[Categories] ([Id], [name], [status]) VALUES (3, N'שתילים', 1)
INSERT [dbo].[Categories] ([Id], [name], [status]) VALUES (4, N'ערכות שתילה', 0)
INSERT [dbo].[Pass] ([Id], [pass1], [status]) VALUES (1, N'12345678', 0)
INSERT [dbo].[Pass] ([Id], [pass1], [status]) VALUES (2, N'12345678', 0)
SET IDENTITY_INSERT [dbo].[Products] ON 

INSERT [dbo].[Products] ([IdProduct], [name], [picture], [price], [stock], [category], [status]) VALUES (1, N'סל בוקט', N'סל-80-שח-בוקט-בודד-ממשי-65-שח.jpg', 79.9, 10, 1, 1)
SET IDENTITY_INSERT [dbo].[Products] OFF
CREATE NONCLUSTERED INDEX [IX_FK_Products_ToCategory] ON [dbo].[Products]
(
	[category] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
SET ANSI_PADDING ON

CREATE NONCLUSTERED INDEX [IX_FK_Order_ToCCustomer] ON [dbo].[Order]
(
	[customerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
CREATE NONCLUSTERED INDEX [IX_FK_Order_ToWish] ON [dbo].[Order]
(
	[wishPage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
CREATE NONCLUSTERED INDEX [IX_FK_ProductsInOrder_ToOrder] ON [dbo].[ProductsInOrder]
(
	[orderNum] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
CREATE NONCLUSTERED INDEX [IX_FK_ProductsInOrder_ToProduct] ON [dbo].[ProductsInOrder]
(
	[productKode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [FK_Products_ToCategory] FOREIGN KEY([category])
REFERENCES [dbo].[Categories] ([Id])
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_ToCategory]
ALTER TABLE [dbo].[Order]  WITH CHECK ADD  CONSTRAINT [FK_Order_ToCCustomer] FOREIGN KEY([customerID])
REFERENCES [dbo].[Customers] ([customerID])
ALTER TABLE [dbo].[Order] CHECK CONSTRAINT [FK_Order_ToCCustomer]
ALTER TABLE [dbo].[Order]  WITH CHECK ADD  CONSTRAINT [FK_Order_ToCities] FOREIGN KEY([city])
REFERENCES [dbo].[Cities] ([Id])
ALTER TABLE [dbo].[Order] CHECK CONSTRAINT [FK_Order_ToCities]
ALTER TABLE [dbo].[Order]  WITH CHECK ADD  CONSTRAINT [FK_Order_ToWish] FOREIGN KEY([wishPage])
REFERENCES [dbo].[WishPage] ([pageKode])
ALTER TABLE [dbo].[Order] CHECK CONSTRAINT [FK_Order_ToWish]
ALTER TABLE [dbo].[ProductsInOrder]  WITH CHECK ADD  CONSTRAINT [FK_ProductsInOrder_ToOrder] FOREIGN KEY([orderNum])
REFERENCES [dbo].[Order] ([orderNum])
ALTER TABLE [dbo].[ProductsInOrder] CHECK CONSTRAINT [FK_ProductsInOrder_ToOrder]
ALTER TABLE [dbo].[ProductsInOrder]  WITH CHECK ADD  CONSTRAINT [FK_ProductsInOrder_ToProduct] FOREIGN KEY([productKode])
REFERENCES [dbo].[Products] ([IdProduct])
ALTER TABLE [dbo].[ProductsInOrder] CHECK CONSTRAINT [FK_ProductsInOrder_ToProduct]
