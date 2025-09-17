using Business.Concrete;
using Entities.Concrete;



Person person1 = new Person();
person1.FirstName = "edip";
person1.LastName = "karabiber";
person1.DateOfBirthYear = 8888;
person1.NationalIdentity = 12;

PttManager pttManager = new PttManager(new ForeignerManager());

//bu noktada artık maske verme işini eczanelerinde yapabileceği söylendi. 
//yazılım isterleri arttı bu yüzden yrni bir interface yazdık "ISupplierService"

pttManager.GiveMask(person1);
