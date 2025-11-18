
using Cafe.Application;
using Cafe.Application.Services;
using Cafe.Infrastructure.Factories;
using Cafe.Infrastructure.Observers;
using Cafe.Ui;

//I am using this as "Composition root". I dont know if it's right or best practice

var beverageFactory = new BeverageFactory();
var publisher = new SimpleOrderEventPublisher();
var orderService = new OrderService(publisher, beverageFactory);
var addonsService = new AddOnsService();
var createBaseBeverageService = new CreateBaseBeverageService(beverageFactory);

var consoleLogger = new ConsoleOrderLogger();
var analytics = new InMemoryOrderAnalytics();

publisher.Subscribe(consoleLogger);
publisher.Subscribe(analytics);

var app = new App(orderService, analytics, addonsService, createBaseBeverageService);
app.Run();