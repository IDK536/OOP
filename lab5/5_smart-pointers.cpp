#include <iostream>
#include <utility>
#include <memory>

class Base {
    public:
        Base() {
            std::cout << "Base::Base()\n";
        }

        void method() {
            std::cout << "Base::mathod()\n";
        }

        ~Base() {
            std::cout << "Base::~Base()\n";
        }
};

void func1(std::unique_ptr<Base> obj) {
    std::cout << "func1()\n";
}

std::unique_ptr<Base> func2() {
    std::unique_ptr<Base> ptr = std::make_unique<Base>();
    std::cout << "func2()\n";
    return ptr;
}

void func3(std::shared_ptr<Base> obj) {
    std::cout << "func3()\n";
}

std::shared_ptr<Base> func4() {
    std::shared_ptr<Base> ptr = std::make_shared<Base>();
    std::cout << "func4()\n";

    return ptr;
}

int main() {
    std::cout << "unique_ptr\n\n";

    {
        std::unique_ptr<Base> ptr = std::make_unique<Base>();
        std::cout << "in\n";
    }

    std::cout << "after\n";
    std::cout << "=========================\n";
    {
        // std::unique_ptr<Base> ptr = std::make_unique<Base>();

        // std::unique_ptr<Base> ptr1 = ptr;
    }

    std::cout << "=========================\n";

    {
        std::unique_ptr<Base> ptr = std::make_unique<Base>();
        std::unique_ptr<Base> ptr1 = std::move(ptr);
    }

    std::cout << "=========================\n";

    {
        std::unique_ptr<Base> ptr = std::make_unique<Base>();
        func1(std::move(ptr));

        std::cout<< "after func1\n";
    }

    std::cout << "=========================\n";

    {
        std::unique_ptr<Base> ptr = func2();

        std::cout<< "after func2\n";
    }

    std::cout << "=========================\n";

    {
        std::unique_ptr<Base> ptr = std::make_unique<Base>();
        ptr.reset();

        std::cout<< "in\n";
    }
    std::cout << "=========================\n";

    std::cout << "\nshared_ptr\n\n";

    std::cout << "=========================\n";
    {
        std::shared_ptr<Base> ptr = std::make_shared<Base>();

        std::shared_ptr<Base> ptr1 = ptr;

        std::cout << ptr.use_count() << '\n';

        ptr.reset();
        std::cout << "after ptr.reset()\n";
    }
    std::cout << "=========================\n";


    {
        std::shared_ptr<Base> ptr = std::make_shared<Base>();

        func3(ptr);
        std::cout << "after func3\n";
    }

    std::cout << "=========================\n";

    {
        std::shared_ptr<Base> ptr = func4();
        std::cout << "after func4\n";
    }

}