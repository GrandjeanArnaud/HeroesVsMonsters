# Exercice récapitulatif : Heroes Vs Monsters

Bienvenue dans la forêt de **« Shorewood »**, forêt enchantée du pays de **« Stormwall »**.
Dans cette forêt se livre un combat acharné entre les héros d'une part et les monstres d'autre part.

Notre rôle est de donner vie à cette forêt au travers d'un programme écrit en console reprenant tous les concepts orientés objets vus au cours.

---

## 1. Description du Monde

Nous retrouvons deux familles de personnages :
* **Les héros :** Humain ou Nain
* **Les monstres :** Loup, Orque ou Dragonnet

### Caractéristiques de base
Chaque personnage possède différentes caractéristiques :
* **Endurance (End)**
* **Force (For)**
* **Points de vie (PV)**

#### Calcul des caractéristiques principales
* La **force** et l'**endurance** sont calculées à la création du personnage en lançant, pour chacune d'elles, **quatre dés à 6 faces** et en n'en reprenant que les **3 meilleurs**.
* Les **points de vie (PV)** sont déterminés par l'endurance additionnée avec le modificateur basé sur l'endurance.

---

## 2. Règles et Mécaniques de Jeu

### A. Le Modificateur
Le modificateur se base sur le score de la caractéristique pour ajouter un bonus ou un malus selon les règles suivantes :
* Si la caractéristique est **inférieure à 5** : on ajoute **-1**
* Sinon, si elle est **inférieure à 10** : on ajoute **0**
* Sinon, si elle est **inférieure à 15** : on ajoute **+1**
* Sinon (15 et plus) : on ajoute **+2**

### B. L'Action « Frappe »
* Lorsqu'un personnage frappe sur un autre, les dégâts sont déterminés par le jet d'**un dé à 4 faces** auquel on ajoute le **modificateur de Force**.
* Une fois calculés, les dégâts sont retirés des points de vie de la cible.
* Tout personnage **meurt** lorsque ses points de vie sont **$\le 0$**.

### C. Butin et Repos (Loot)
* Les héros, en tuant les monstres, vont les dépouiller de leur richesse (**Or** et/ou **Cuir**), qu'ils vont stocker **sans limite**.
* L'or et le cuir sont calculés à la création du monstre :
  * L'or est calculé sur base d'un **dé à 6 faces**.
  * Le cuir est calculé sur base d'un **dé à 4 faces**.
* Après chaque combat, les héros se reposent, restaurent leurs points de vie et affronteront le monstre suivant jusqu'à leur mort.

---

## 3. Spécificités des Races et Monstres

### Les Héros
* **Les Humains :** Ont **+1** aux caractéristiques de Force et d'Endurance.
* **Les Nains :** Ont **+2** en Endurance.

### Les Monstres
* **Les Loups :** 
  * Peuvent être dépecés (donnent du cuir).
* **Les Orques :** 
  * Ont **+1** en Force.
  * Ont de l'or.
* **Les Dragonnets :** 
  * Ont **+1** en Endurance.
  * Ont de l'or.
  * Peuvent être dépecés (donnent du cuir).

---

## 4. Contraintes Techniques

* La force et l'endurance sont des propriétés en **lecture seule**.
* La propriété **PV** est :
  * *Si les délégués ont été vus :* `private` aussi bien en lecture qu'en écriture.
  * *Sinon :* en lecture seule.
* Les bonus d'endurance et de force offerts par les classes (Humain, Nain, Orque et Dragonnet) **ne doivent pas modifier** la caractéristique de base du personnage.
* La **classe Dé** contient deux propriétés en lecture seule (`Minimum` et `Maximum`) ainsi qu'une méthode `Lance()` qui retourne un entier aléatoire.
* La classe **`Random`** de .NET devrait vous aider.

---

## 5. Exercice Supplémentaire

* Prévoir une zone de jeu de **15 sur 15**, contenant une **dizaine de monstres** espacés d'**au moins 2 cases** (horizontale et verticale) les uns des autres.
* Pour ce faire, ajouter aux personnages deux propriétés **X** et **Y** qui vont déterminer la position de chaque personnage sur le plateau. Leur position est connue à la création.
* Les monstres sont **cachés** et n'apparaissent qu'une fois le combat commencé.
* Le combat commencera automatiquement lorsque le héros se positionnera à côté, horizontalement ou verticalement, d'un monstre.
* Représentation visuelle sur la carte :
  * Le héros : **H**
  * Le loup : **L**
  * L'orque : **O**
  * Le dragonnet : **D**
* Le jeu s'arrête lorsqu'il n'y a **plus de monstres** sur la carte ou que **le héros meurt**.