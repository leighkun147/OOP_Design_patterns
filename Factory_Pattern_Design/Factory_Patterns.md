->factory patters are part of design patters, that aim in controlling the creation/instanciation of a new object. (<<new>> ing )

->we should consider factory patters when we are creating a new instances identically at two+  different places. (then bring the creation in to one place where you can control the creation.)
->factory pattern design also enables us not to hand over our object creation logic to the client.(moving the newing/ object creation away fropm the client).
-> encapsulation of object creation 
->Promotes OCP 
->centeral point of control and configuration for object creation 
->testing and mocking of a client code