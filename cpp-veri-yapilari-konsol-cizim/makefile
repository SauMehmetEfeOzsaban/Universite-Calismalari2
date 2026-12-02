all: derle bagla calistir

derle:
	g++ -I./include -c ./src/Canvas.cpp -o ./lib/Canvas.o
	g++ -I./include -c ./src/Shape.cpp -o ./lib/Shape.o
	g++ -I./include -c ./src/Triangle.cpp -o ./lib/Triangle.o
	g++ -I./include -c ./src/Rectangle.cpp -o ./lib/Rectangle.o
	g++ -I./include -c ./src/Star.cpp -o ./lib/Star.o
	g++ -I./include -c ./src/ShapeList.cpp -o ./lib/ShapeList.o
	g++ -I./include -c ./src/MainList.cpp -o ./lib/MainList.o
	g++ -I./include -c ./src/ShapeFactory.cpp -o ./lib/ShapeFactory.o
	g++ -I./include -c ./src/main.cpp -o ./lib/main.o

bagla:
	g++ ./lib/Canvas.o ./lib/Shape.o ./lib/Triangle.o ./lib/Rectangle.o ./lib/Star.o ./lib/ShapeList.o ./lib/MainList.o ./lib/ShapeFactory.o ./lib/main.o -o ./bin/program.exe

calistir:
	./bin/program.exe

temizle:
	del .\lib\*.o
	del .\bin\program.exe	