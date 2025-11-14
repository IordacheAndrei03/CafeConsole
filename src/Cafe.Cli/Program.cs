
using Cafe.Application;
using Cafe.Application.Factories;
using Cafe.Application.Interfaces;
using Cafe.Application.Services;
using Cafe.Domain.Events;
using Cafe.Infrastructure.Factories;
using Cafe.Infrastructure.Observers;
using Cafe.Ui;

//I am using this as "Composition root". I dont know if it's right or best practice

IBeverageFactory beverageFactory = new BeverageFactory();
var publisher = new SimpleOrderEventPublisher();
IOrderService orderService = new OrderService(publisher);

var consoleLogger = new ConsoleOrderLogger();
var analytics = new InMemoryOrderAnalytics();

publisher.Subscribe(consoleLogger);
publisher.Subscribe(analytics);

var app = new App(beverageFactory,orderService, analytics);
app.Run();