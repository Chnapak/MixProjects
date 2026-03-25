from manim import * 
import random

class CandySimulationExample(Scene):
    def construct(self):

        # User inputs
        drawingsPerLoop = 6
        maxPerColor = 1 
        loops = 1
        instantSkip = True # Skip rest of the loop if loop has a pair of same color.
        hadPair = 0

        mnm1 = Circle(radius=1.0).move_to([-4, 0, 0])
        mnm2 = Circle(radius=1.0, color=ORANGE).move_to([0, 0, 0])
        mnm3 = Circle(radius=1.0, color=YELLOW).move_to([4, 0, 0])
        mnm4 = Circle(radius=1.0, color=GREEN).move_to([-4, -3, 0])
        mnm5 = Circle(radius=1.0, color=BLUE).move_to([0, -3, 0])
        mnm6 = Circle(radius=1.0, color="#A52A2A").move_to([4, -3, 0])

        selected = Circle(radius=0.5,color=WHITE).move_to([1,3,0]).set_opacity([1])

        coordinates = [[-4, 0, 0], [0, 0, 0], [4, 0, 0], [-4, -3, 0], [0, -3, 0], [4, -3, 0]]

        colors = [RED, ORANGE, YELLOW, GREEN, BLUE, "#A52A2A"]

        totalCounter = MathTex("0").move_to([-1,3,0])

        self.wait(1)
        self.play(FadeIn(mnm1, mnm2, mnm3, mnm4, mnm5, mnm6, selected, totalCounter))
        self.wait(1)

        for i in range(loops):

            counter1 = MathTex("1").move_to([-4, 0, 0])
            counter2 = MathTex("1").move_to([0, 0, 0])
            counter3 = MathTex("1").move_to([4, 0, 0])
            counter4 = MathTex("1").move_to([-4, -3, 0])
            counter5 = MathTex("1").move_to([0, -3, 0])
            counter6 = MathTex("1").move_to([4, -3, 0])

            appearsList = [0, 0, 0, 0, 0, 0] 

            for draw in range(drawingsPerLoop):
                num = random.randrange(1,7)

                selectedTransform = Circle(radius=0.5,color=colors[num-1]).move_to([1,3,0]).set_opacity([1])

                totalCounterTransform = MathTex((draw+1).__str__()).move_to([-1,3,0])

                self.play(Transform(selected, selectedTransform), Transform(totalCounter, totalCounterTransform), runtime=1)
                self.wait(0.1)

                if appearsList[num - 1] != 0:

                    replacement = MathTex((appearsList[num-1] + 1).__str__()).move_to(coordinates[num - 1])

                    if appearsList[num - 1] >= maxPerColor & instantSkip:
                        replacement.set_color(RED)
                    
                    if num == 1:
                        self.play(Transform(counter1, replacement))
                    elif num == 2:
                        self.play(Transform(counter2, replacement))
                    elif num == 3:
                        self.play(Transform(counter3, replacement))
                    elif num == 4:
                        self.play(Transform(counter4, replacement))
                    elif num == 5:
                        self.play(Transform(counter5, replacement))
                    elif num == 6:
                        self.play(Transform(counter6, replacement))
                else:

                    if num == 1:
                        self.play(FadeIn(counter1))
                    elif num == 2:
                        self.play(FadeIn(counter2))
                    elif num == 3:
                        self.play(FadeIn(counter3))
                    elif num == 4:
                        self.play(FadeIn(counter4))
                    elif num == 5:
                        self.play(FadeIn(counter5))
                    elif num == 6:
                        self.play(FadeIn(counter6))


                if appearsList[num - 1] >= maxPerColor & instantSkip:
                        hadPair += 1
                        self.wait(1)
                        break

                appearsList[num - 1] += 1

                self.wait(0.1)

            totalCounterRestore = MathTex("0").move_to([-1,3,0])
            
            selectedRestore = Circle(radius=0.5,color=WHITE).move_to([1,3,0]).set_opacity([1])

            if i == 0:
                percentage = MathTex(round(100.0 * hadPair, 4).__str__() + "%").move_to([0,2,0])
                self.play(Transform(totalCounter, totalCounterRestore), Transform(selected, selectedRestore), FadeIn(percentage), runtime=0.1)
            else:
                var = round((100 * hadPair / (i+1)), 4).__str__()
                percentageNew = MathTex(var + "%").move_to([0,2,0])

                self.play(Transform(totalCounter, totalCounterRestore), Transform(selected, selectedRestore), Transform(percentage, percentageNew), runtime=0.1)
            
            if appearsList[0] != 0:
                self.play(FadeOut(counter1), runtime=0.1)
                
            if appearsList[1] != 0:
                self.play(FadeOut(counter2), runtime=0.1)

            if appearsList[2] != 0:
                self.play(FadeOut(counter3), runtime=0.1)

            if appearsList[3] != 0:
                self.play(FadeOut(counter4), runtime=0.1)

            if appearsList[4] != 0:
                self.play(FadeOut(counter5), runtime=0.1)

            if appearsList[5] != 0:
                self.play(FadeOut(counter6), runtime=0.1)

class NumberSimulation(Scene):
    def construct(self):
        baseLine = Line([-7,-4,0], [7,-4,0])

        self.play(Create(baseLine))

        for i in range(8):
            barrierLine = Line([-7 + 2*i,-4 ,0], [-7 + 2*i,4 ,0])
            self.play(Create(barrierLine, run_time=0.2))

        num0 = MathTex("0").move_to([-6,0,0]).set_opacity(0.5)
        num1 = MathTex("1").move_to([-4,0,0]).set_opacity(0.5)
        num2 = MathTex("2").move_to([-2,0,0]).set_opacity(0.5)
        num3 = MathTex("3").move_to([0,0,0]).set_opacity(0.5)
        num4 = MathTex("4").move_to([2,0,0]).set_opacity(0.5)
        num5 = MathTex("5").move_to([4,0,0]).set_opacity(0.5)
        num6 = MathTex("6").move_to([6,0,0]).set_opacity(0.5)

        self.play(Create(num0), Create(num1), Create(num2), Create(num3), Create(num4), Create(num5), Create(num6))

        self.wait(0.5)
        
        self.play(FadeOut(num0, num1, num2, num3, num4, num5, num6))

        self.wait(0.5)

        data = [[], [], [], [], [], [], []]
        remember = []
        for i in range(100):
            num = random.randrange(1,1001)

            remainder = num % 7

            number = MathTex(num, font_size=40).move_to([-6 + remainder*2, -3.5 + 0.35*len(data[remainder]),0])

            self.play(Create(number))

            data[remainder].append(num)

            check = False

            for j in range(7):
                if (len(data[j]) == 15):
                    check = True
                    remember = data[j]

                    highlight = Polygon([-7 + j*2, -4, 0], [-5 + j*2, -4, 0], [-5 + j*2, 4, 0], [-7 + j*2, 4, 0]).set_stroke(RED)
                    self.play(DrawBorderThenFill(highlight))


            if (check):
                break


        self.wait()
            
            
        self.play(
        *[FadeOut(mob)for mob in self.mobjects]
            # All mobjects in the screen are saved in self.mobjects
        )
        self.wait()

        for i in range(14):
            for j in range(14-i):
                a = remember[i]
                b = remember[i+j+1]

                if a > b:
                    equation = MathTex(str(a) + "-" + str(b) + "=" + str(a-b) + "= 7*" + str(int((a-b))/7))
                else:
                    equation = MathTex(str(b) + "-" + str(a) + "=" + str(b-a) + "= 7*" + str(int((b-a))/7))

                if ((b-a)%7 == 0):
                    equation.set_color(GREEN)
                else:
                    equation.set_color(RED)
                
                self.play(Create(equation))
                self.wait()
                self.play(FadeOut(equation))
                self.wait()


            #a = remember[0]
            #b = remember[1]

            #if a > b:
            #    math = MathTex(a + "-" + b + "=" + (a-b))
            #else:
                #math = MathTex(b + "-" + a + "=" + (b-a))

            #if (a-b)%7==0:
                #math.set_color(GREEN)
            #else:
                #math.set_color(RED)

            #self.play(math)
            #self.wait()

            #for i in range(14):
                #for j in range(14-i):
                    #a = remember[i]
                    #b = remember[i+j]
                    #if a > b:
                        #new = MathTex(a + "-" + b + "=" + (a-b))
                    #else:
                        #new = MathTex(b + "-" + a + "=" + (b-a))

                    #if (a-b)%7==0:
                        #new.set_color(GREEN)
                    #else:
                        #new.set_color(RED)

                    #self.play(Transform(math, new))
                    #self.wait()

                        

class Equal(Scene):
    def construct(self):
        twoormore = MathTex("\ge 2").move_to([-2,0,0])
        self.play(Create(twoormore))
        self.wait()
        
        implies = MathTex("\iff")
        self.play(Create(implies))
        self.wait()

        oneorless = MathTex("\le 1").move_to([2,0,0])
        self.play(Create(oneorless))
        self.wait()

        self.play(FadeOut(twoormore, implies, oneorless))
        self.wait()

class LastMnM(Scene):
    def construct(self):
        skittle = Tex('7th M$\&$M $\\iff$ a pair of the same color will exist')

        skittle2 = Tex("7th M$\&$M isn't necessarily in the pair itself.")

        self.play(Create(skittle))
        self.wait()
        self.play(Transform(skittle, skittle2))
        self.wait()
        self.play(FadeOut(skittle))

class Divis(Scene):
    def construct(self):
        fourteen = MathTex("14")
        isDivis = Tex("Is divisible by 7").move_to([0,-1,0])

        fourteenAndRemaninder = MathTex("14+5")
        fourteenAndRemaninder[0][3:4].set_color(RED)
        isntDivis = Tex("Isn't divisible by 7").move_to([0,-1,0])
        isntDivis[0][0:5].set_color(RED)

        remainder = MathTex("5")
        remainder[0][0:1].set_color(RED)
        isRem = Tex("is the remainder").set_color(RED).move_to([0,-1,0])

        self.wait()
        self.play(FadeIn(fourteen, isDivis))
        self.wait()
        self.play(Transform(fourteen, fourteenAndRemaninder), Transform(isDivis, isntDivis), runtime = 1)
        self.wait()
        self.play(Transform(fourteen, remainder), Transform(isDivis, isRem), runtime = 1)
        self.wait()
        self.play(FadeOut(fourteen, isDivis))
        self.wait()

class Subtraction(Scene):
    def construct(self):
        fifteen = MathTex("15").set_color(RED)
        text = Tex("and")
        eight = MathTex("8").set_color(RED)

        text.next_to(fifteen, RIGHT)
        eight.next_to(text, 2*RIGHT)


        numbers = VGroup(fifteen, text, eight)
        numbers.move_to(ORIGIN)

        fifteen1 = MathTex("(14 + 1)")
        fifteen1[0][4:5].set_color(RED)
        text = Tex(" and ")
        eight1 = MathTex("(7+1)")
        eight1[0][3:4].set_color(RED)

        text.next_to(fifteen1, RIGHT)
        eight1.next_to(text, RIGHT)

        numberRemainder = VGroup(fifteen1, text, eight1)
        numberRemainder.move_to(ORIGIN)

        fifteen2 = MathTex("(14 + 1)")
        fifteen2[0][4:5].set_color(RED)
        eight2 = MathTex("(7+1)")
        eight2[0][3:4].set_color(RED)
        minus = MathTex("-")
        minus.next_to(fifteen2, RIGHT)
        eight2.next_to(minus, RIGHT)
        
        minusNumbers = VGroup(fifteen2, minus, eight2)
        minusNumbers.move_to(ORIGIN)

        fifteen3 = MathTex("(14)")
        minus1 = MathTex("-")
        eight3 = MathTex("(7)")

        minus1.next_to(fifteen3, RIGHT)
        eight3.next_to(minus1, RIGHT)

        resultNumbers = VGroup(fifteen3, eight3, minus1)
        resultNumbers.move_to(ORIGIN)

        arent = Tex("Not divisble by 7").move_to([0,-1,0])
        arent.set_color(RED)

        are = Tex("Divisble by 7").move_to([0,-1,0])

        self.wait()
        self.play(FadeIn(numbers), FadeIn(arent))
        self.wait()
        self.play(Transform(numbers, numberRemainder))
        self.wait()
        self.play(Transform(numbers, minusNumbers), Transform(arent, are))
        self.wait()
        self.play(Transform(numbers, resultNumbers))
        self.wait()
        self.play(
        *[FadeOut(mob)for mob in self.mobjects]
            # All mobjects in the screen are saved in self.mobjects
        )
        self.wait()

class Proof(Scene):
    def construct(self):
        proof = MathTex("100 > 7 * 14")
        proof1 = MathTex("100 > 98")
        proof1.set_color(GREEN)
        
        self.wait()
        self.play(Create(proof))
        self.wait()
        self.play(Transform(proof, proof1))
        self.wait()
        self.play(
        *[FadeOut(mob)for mob in self.mobjects]
            # All mobjects in the screen are saved in self.mobjects
        )
        self.wait()

class ReverseProof(Scene):
    def construct(self):
        amount = MathTex("100 > 7*(15-1)")
        implies1 = MathTex("\implies")

        amount.next_to(implies1, LEFT)
        line1 = VGroup(amount, implies1)
        line1.move_to([0,2,0])

        sameRemainder = Tex("15 numbers have the same remainder")
        implies2 = MathTex("\implies")

        sameRemainder.next_to(implies2, LEFT)
        line2 = VGroup(sameRemainder, implies2)
        line2.move_to(ORIGIN)

        sameRemainder = Tex("Subtracting two of those get us a divisible number")
        sameRemainder.move_to([0,-2,0])


        self.wait()
        self.play(FadeIn(line1))
        self.wait()
        self.play(FadeIn(line2))
        self.wait()
        self.play(FadeIn(sameRemainder))
        self.wait()



        
