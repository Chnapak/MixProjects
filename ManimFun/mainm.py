from manim import * 

class PolygonIntro(Scene):
    def construct(self):
        shape = Square(2, color=RED,fill_opacity = 0)
        shape_filled = Square(2, color=RED,fill_opacity = 0.3)
        shape2 = Rectangle(width=3, height=1, color=BLUE, fill_opacity=0.3)
        shape3 = Polygon(DOWN+LEFT, UP, UP+2*RIGHT, DOWN+RIGHT, color=GREEN, fill_opacity=0.3)
        shape4 = Polygon(DOWN+3*LEFT, UP+1*LEFT, UP+3*RIGHT, DOWN+1*RIGHT, color=GOLD, fill_opacity=0.3)
        shape5 = Polygon(DOWN+2*LEFT, UP+1*LEFT, UP+1*RIGHT, DOWN+2*RIGHT, color=PURPLE, fill_opacity=0.3)
        shape6 = Polygon(1.5*DOWN, 0.5*UP+LEFT, 1.5*UP, 0.5*UP+RIGHT, color=PINK, fill_opacity=0.3)
        shape7 = Polygon(DOWN+2*LEFT, UP+LEFT, RIGHT, 2*RIGHT+DOWN, color=GRAY, fill_opacity=0.3)

        triangle1 = Triangle(color=ORANGE, fill_opacity=0.3)


        area_wl = MathTex("w \cdot l")
        area_aa = MathTex("a \cdot a")
        area_a2 = MathTex("a^2")

        header = Text("Area")
        header.move_to([0, 2, 0])
        
        self.play(DrawBorderThenFill(shape), runtime = 1)
        self.wait(1)
        self.play(Write(area_wl), runtime = 1)
        self.wait(1)
        self.play(Transform(area_wl, area_aa), runtime = 1)
        self.wait(1)
        self.play(Transform(area_wl, area_a2), runtime = 1)
        self.wait(1)
        self.play(Write(header), FadeOut(area_wl), Transform(shape, shape_filled), runtime = 1)
        self.wait(1)
        self.remove(shape)
        self.play(FadeOut(header), Transform(shape_filled, triangle1),runtime = 1)
        self.wait(1)
        self.remove(shape_filled)
        self.play(Transform(triangle1, shape2), runtime=1)
        self.wait(1)
        self.remove(shape2)
        self.play(Transform(triangle1, shape3), runtime=1)
        self.wait(1)
        self.remove(shape3)
        self.play(Transform(triangle1, shape4), runtime=1)
        self.wait(1)
        self.remove(shape4)
        self.play(Transform(triangle1, shape5), runtime=1)
        self.wait(1)
        self.remove(shape5)
        self.play(Transform(triangle1, shape6), runtime=1)
        self.wait(1)
        self.remove(shape6)
        self.play(Transform(triangle1, shape7), runtime=1)
        self.wait(5.5)
        self.play(FadeOut(shape6), runtime=1)
        self.wait(1)


class RectangleScene(Scene):
    def construct(self):
        introshape = Rectangle(width=3, height=1, color=BLUE, fill_opacity=0.3)
        introshape.move_to([0,2,0])

        header = Text("Proposition 1")
        statement = Text("The area of any rectangle can be described with the formula for a square.", font_size= 24)
        statement.move_to([0,-1,0])

        self.play(Write(header), DrawBorderThenFill(introshape), runtime = 1)
        self.wait(1)
        self.play(Write(statement), runtime = 2)
        self.wait(1)
        self.play(FadeOut(header), FadeOut(introshape), FadeOut(statement), runtime = 1)
        self.wait(1)

        introshape.move_to([0,0,0])
        
        side_a = MathTex("a")
        side_a.move_to([2, 0, 0])

        side_b = MathTex("b")
        side_b.move_to([0, -1, 0])


        self.play(DrawBorderThenFill(introshape), runtime = 1)
        self.wait(1)
        self.play(Write(side_a), Write(side_b), runtime = 1)
        self.wait(1)

        square_a = Square(1, color=RED, fill_opacity = 0.3)
        square_a.move_to([-2,0,0])

        square_b = Square(3, color=GREEN, fill_opacity = 0.3)
        square_b.move_to([0,2,0])

        self.play(FadeIn(square_a), FadeIn(square_b), runtime = 1)
        self.wait(1)

        area_a = MathTex("a^2")
        area_a.move_to([-2,0,0])
        area_b = MathTex("b^2")
        area_b.move_to([0,2,0])

        self.play(Write(area_a), Write(area_b), runtime=1)
        self.wait(1)

        rectangle_2 = Rectangle(width=1, height=3, color=BLUE, fill_opacity=0.3)
        rectangle_2.move_to([-2,2,0])

        self.play(FadeIn(rectangle_2), runtime=1)
        self.wait(1)

        pre_formula_1 = MathTex("+")
        pre_formula_2 = MathTex("2 \cdot")
        pre_formula_3 = MathTex("+")

        mini_a = Square(0.1, color=RED, fill_opacity = 0.3)
        mini_b = Square(0.3, color=GREEN, fill_opacity = 0.3)
        mini_rec = Rectangle(width=0.3, height = 0.1, color=BLUE, fill_opacity=0.3)

        mini_a.move_to([-2.5, -3, 0])
        pre_formula_1.move_to([-1.5, -3, 0])
        pre_formula_2.move_to([-0.25, -3, 0])
        mini_rec.move_to([0.25,-3,0])
        pre_formula_3.move_to([1.5, -3, 0])
        mini_b.move_to([2.5, -3, 0])


        self.play(FadeIn(mini_a), FadeIn(pre_formula_1), FadeIn(pre_formula_2), FadeIn(mini_rec), FadeIn(pre_formula_3), FadeIn(mini_b), runtime=1)
        self.wait(1)
        self.play(FadeOut(mini_a), FadeOut(pre_formula_1), FadeOut(pre_formula_2), FadeOut(mini_rec), FadeOut(pre_formula_3), FadeOut(mini_b), runtime=1)
        self.wait(1)

        side_a_2 = MathTex("a")
        side_a_2.move_to([-2, -1, 0])

        side_b_2 = MathTex("b")
        side_b_2.move_to([2, 2, 0])

        plus_1 = MathTex("+")
        plus_1.move_to([-1, -1, 0])

        plus_2 = MathTex("+") 
        plus_2.move_to([2, 1, 0])


        self.play(Write(side_a_2), Write(side_b_2), Write(plus_1), Write(plus_2),  runtime=1)
        self.wait(1)

        equal_1 = MathTex("=")
        equal_1.move_to([2, 1.5, 0])
        equal_2 = MathTex("=")
        equal_2.move_to([-3, -3, 0])

        formula_1 = MathTex("(a+b)^2")
        formula_1.move_to([0,-3,0])

        formula_2 = MathTex("a^2+2ab+b^2")
        formula_2.move_to([0,-3,0])

        formula_3 = MathTex("2ab")
        formula_3.move_to([0, -3, 0])

        formula_4 = MathTex("ab")
        formula_4.move_to([0, -3, 0])

        self.play(FadeOut(side_a_2), FadeOut(side_a), FadeOut(side_b_2), FadeOut(side_b), FadeOut(plus_1), FadeOut(plus_2), FadeIn(equal_1), FadeIn(equal_2), FadeIn(formula_1), runtime=1)
        self.wait(1)
        self.play(Transform(formula_1, formula_2), runtime = 1)
        self.wait(1)
        self.play(FadeOut(square_b), FadeOut(square_a), FadeOut(area_a), FadeOut(area_b), Transform(formula_1, formula_3),runtime = 1)
        self.wait(1)

        introshape_1 = Rectangle(width=3, height=1, color=BLUE, fill_opacity=0.3)
        introshape_1.move_to([0,1.5,0])

        self.play(Transform(formula_1, formula_4), FadeOut(rectangle_2), FadeIn(introshape_1) , FadeOut(introshape), runtime = 1)
        self.wait(1)
        self.play(FadeOut(introshape_1), FadeOut(equal_1), FadeOut(equal_2), FadeOut(formula_1), runtime=1)
        self.wait(1)


class TriangleScene(Scene):
    def construct(self):

        introshape = Triangle(color=BLUE, fill_opacity=0.3)
        introshape.move_to([0,2,0])

        header = Text("Proposition 2")
        statement = Text("The area of any triangle can be described with the formula for a square.", font_size= 24)
        statement.move_to([0,-1,0])

        self.play(Write(header), DrawBorderThenFill(introshape), runtime = 1)
        self.wait(1)
        self.play(Write(statement), runtime = 2)
        self.wait(1)
        self.play(FadeOut(header), FadeOut(introshape), FadeOut(statement), runtime = 1)
        self.wait(1)

        
        triangle_1 = Polygon(LEFT+DOWN, 2*LEFT+UP, RIGHT+DOWN, color=BLUE, fill_opacity = 0.3)
        
        line_a = Line(LEFT+DOWN, 2*LEFT+UP, color=RED)

        line_b = Line(2*LEFT+UP, RIGHT+DOWN, color=WHITE)
        line_c = Line(LEFT+DOWN,RIGHT+DOWN, color=RED)

        angle_o = Angle(line_c,line_a, color=RED)

        angle_a = Angle(line_b, line_c)

        height = Line(2*LEFT+UP, 2*LEFT+DOWN, color=GRAY)

        self.play(DrawBorderThenFill(triangle_1), FadeIn(angle_o), FadeIn(angle_a), FadeIn(line_c), FadeIn(line_a), FadeIn(line_b), runtime = 1)
        self.wait(1)
        self.play(FadeIn(height), runtime=1)
        self.wait(1)
        self.play(FadeOut(line_a),FadeOut(line_b),FadeOut(line_c),FadeOut(angle_o), FadeOut(triangle_1), FadeOut(height),runtime=1)
        self.wait(1)

        h = MathTex("h")
        h.move_to([-0.5,-0.5,0])
        b = MathTex("b")
        b.move_to([0,-1.5,0])

        new_triangle = Polygon([-2,-1,0], [-1,1,0], [2,-1,0], color=BLUE, fill_opacity=0.3)

        self.play(DrawBorderThenFill(new_triangle), FadeIn(b), runtime=1)
        self.wait(1)

        height_new = Line([-1,-1,0], [-1,1,0], color=BLUE)
        height_a = Line([-1.5, -1, 0], [-1.5, 0, 0])
        height_b = Line([0.5, -1, 0], [0.5, 0, 0])

        self.play(FadeIn(height_new), FadeIn(h), runtime=1)
        self.wait(1)
        self.play(FadeIn(height_a), FadeIn(height_b), runtime=1)
        self.wait(1)

        poly_a = Polygon([-2, -1, 0], [-1.5, -1, 0], [-1.5, 0, 0], color=RED)
        poly_b = Polygon([-1.5, -1, 0], [-1.5, 0, 0], [-1,1,0], [-1,-1,0], color=YELLOW)
        poly_c = Polygon([-1,1,0], [-1,-1,0], [0.5, -1, 0], [0.5, 0, 0], color=GREEN)
        poly_d = Polygon([0.5, -1, 0], [0.5, 0, 0], [2,-1,0] ,color=BLUE)

        self.play(FadeIn(poly_a), FadeIn(poly_b), FadeIn(poly_c), FadeIn(poly_d), FadeOut(new_triangle),runtime=1)
        self.wait(1)

        poly_a_2 = Polygon([-1.5, 0, 0], [-1,1,0], [-1.5,1,0], color=RED)
        poly_d_2 = Polygon([0.5, 1, 0], [-1,1,0], [0.5, 0, 0], color=BLUE)
        
        half_b = MathTex(r"\frac{b}{2}")
        half_b.move_to([0,-2,0])

        self.play(Transform(poly_a, poly_a_2),Transform(poly_d, poly_d_2), Transform(b, half_b), runtime=1)
        self.wait(1)

        equals = MathTex(r"= \frac{bh}{2}")
        equals.move_to(2*RIGHT)

        self.play(FadeIn(equals))
        self.wait(1)
        self.play(FadeOut(poly_a, poly_b, poly_c, poly_d, equals, b, h, height_new, height_a, height_b), runtime = 1)
        self.wait(1)


class ParallelogramScene(Scene):
    def construct(self):
        introshape = Polygon(DOWN+LEFT, UP, UP+2*RIGHT, DOWN+RIGHT, color=BLUE, fill_opacity=0.3)
        introshape.move_to([0,2,0])

        header = Text("Proposition 3")
        statement = Text("The area of any parallelogram can be described with the formula for a square.", font_size= 24)
        statement.move_to([0,-1,0])

        self.play(Write(header), DrawBorderThenFill(introshape), runtime = 1)
        self.wait(1)
        self.play(Write(statement), runtime = 2)
        self.wait(1)
        self.play(FadeOut(header), FadeOut(introshape), FadeOut(statement), runtime = 1)
        self.wait(1)

        new_shape = Polygon(DOWN+LEFT, UP, UP+2*RIGHT, DOWN+RIGHT, color=BLUE, fill_opacity=0.3)

        self.play(DrawBorderThenFill(new_shape), runtime = 1)
        self.wait(1)

        height = Line(UP+RIGHT, DOWN+RIGHT)

        b = MathTex("b")
        b.move_to(1.5*UP+RIGHT)

        h = MathTex("h")
        h.move_to(0.5*RIGHT)

        self.play(FadeIn(height), Write(h), Write(b),runtime = 1)
        self.wait(1)

        poly_a = Polygon(DOWN+LEFT, UP, UP+RIGHT, DOWN+RIGHT, color=BLUE)
        poly_b = Polygon(UP+RIGHT, DOWN+RIGHT, UP+2*RIGHT, color = ORANGE)

        self.play(FadeIn(poly_a, poly_b), FadeOut(new_shape), runtime = 1)
        self.wait(1)

        poly_moved = Polygon(UP+RIGHT, DOWN+RIGHT, UP+2*RIGHT, color = ORANGE)
        poly_moved.move_to(0.5*LEFT)

        b_2 = MathTex("b")
        b_2.move_to([0,1.5,0])

        self.play(Transform(poly_b, poly_moved),Transform(b, b_2) , runtime = 1)
        self.wait(1)

        equals = MathTex(r"= bh")
        equals.move_to(3*RIGHT)

        self.play(FadeIn(equals), runtime = 1)
        self.wait(1)
        self.play(FadeOut(equals, b, h, height, poly_a, poly_b), runtime=1)
        self.wait(1)

class TrapezoidScene(Scene):
    def construct(self):
        introshape = Polygon(DOWN+2*LEFT, UP+LEFT, UP+1*RIGHT, DOWN+2*RIGHT, color=BLUE, fill_opacity=0.3)
        introshape.move_to([0,2,0])

        header = Text("Proposition 4")
        statement = Text("The area of any trapezoid can be described with the formula for a square.", font_size= 24)
        statement.move_to([0,-1,0])

        self.play(Write(header), DrawBorderThenFill(introshape), runtime = 1)
        self.wait(1)
        self.play(Write(statement), runtime = 2)
        self.wait(1)
        self.play(FadeOut(header), FadeOut(introshape), FadeOut(statement), runtime = 1)
        self.wait(1)

        base_a = MathTex(r"a")
        base_a.move_to([0,2,0])

        base_b = MathTex(r"b")
        base_b.move_to([0,-2,0])

        introshape.move_to([0,0,0])
        line1 = Line(UP+LEFT,DOWN+LEFT, color=BLUE)
        line2 = Line(UP+RIGHT,DOWN+RIGHT, color=BLUE)

        base_a_2 = MathTex(r"a")
        base_a_2.move_to([0,-2,0])

        base_b_2_a = MathTex(r"\frac{b-a}{2}")
        base_b_2_b = MathTex(r"\frac{b-a}{2}")

        base_b_2_a.move_to([-2,-2,0])
        base_b_2_b.move_to([2,-2,0])

        base_b_4_a = MathTex(r"\frac{b-a}{4}")
        base_b_4_b= MathTex(r"\frac{b-a}{4}")
        base_b_4_c= MathTex(r"\frac{b-a}{4}")
        base_b_4_d= MathTex(r"\frac{b-a}{4}")
        base_b_4_a.move_to([-2,-2,0])
        base_b_4_b.move_to([2,-2,0])
        base_b_4_c.move_to([-2,2,0])
        base_b_4_d.move_to([2,2,0])

        triagnle_1 = Polygon(DOWN+2*LEFT, 1.5*LEFT, DOWN+1.5*LEFT, color = WHITE, fill_opacity=0.3)
        triagnle_2 = Polygon(DOWN+2*RIGHT, 1.5*RIGHT, DOWN+1.5*RIGHT, color = WHITE, fill_opacity=0.3)
        base_shape = Polygon(1.5*RIGHT, DOWN+1.5*RIGHT, DOWN+1.5*LEFT, 1.5*LEFT, UP+LEFT, UP+RIGHT, color=BLUE, fill_opacity=0.3)


        self.play(FadeIn(introshape), FadeIn(base_a, base_b), runtime=1)
        self.wait(1)
        self.play(FadeIn(line1, line2, base_b_2_a, base_b_2_b), Transform(base_b, base_a_2), runtime=1)
        self.wait(1)

        line3=Line(1.5*LEFT, DOWN+1.5*LEFT, color=WHITE)
        line4=Line(1.5*RIGHT, DOWN+1.5*RIGHT, color=WHITE)

        self.play(FadeIn(line3, line4, base_b_4_c, base_b_4_d, triagnle_1, triagnle_2, base_shape), Transform(base_b_2_a, base_b_4_a), Transform(base_b_2_b, base_b_4_b), FadeOut(introshape), runtime=1)
        self.wait(1)
        
        triagnle_1_a = Polygon(UP+LEFT, 1.5*LEFT, UP+1.5*LEFT, color = BLUE, fill_opacity=0.3)
        triagnle_2_a = Polygon(UP+RIGHT, 1.5*RIGHT, UP+1.5*RIGHT, color = BLUE, fill_opacity=0.3)
        
        eq=MathTex(r"\frac{a+b}{2}")
        height = MathTex(r"h")
        eq.move_to([0,-2,0])
        height.move_to([-2,0,0])

        self.play(Transform(triagnle_1, triagnle_1_a),Transform(triagnle_2, triagnle_2_a), runtime = 1)
        self.wait(1)
        self.play(FadeOut(base_b_2_a, base_b_2_b, base_b_4_c, base_b_4_d, base_b, base_a), FadeIn(eq, height), runtime =1)
        self.wait(1)

        sol = MathTex(r"h\cdot \frac{a+b}{2}")

        self.play(FadeOut(triagnle_1, triagnle_2, base_shape, height, eq, line1, line2, line3, line4), FadeIn(sol), runtime=1)
        self.wait(1)


class KiteScene(Scene):
    def construct(self):
        introshape = Polygon(1.5*DOWN, 0.5*UP+LEFT, 1.5*UP, 0.5*UP+RIGHT, color=BLUE, fill_opacity=0.3)
        introshape.move_to([0,2,0])

        header = Text("Proposition 6")
        statement = Text("The area of any kite can be described with the formula for a square.", font_size= 24)
        statement.move_to([0,-1,0])

        self.play(Write(header), DrawBorderThenFill(introshape), runtime = 1)
        self.wait(1)
        self.play(Write(statement), runtime = 2)
        self.wait(1)
        self.play(FadeOut(header), FadeOut(introshape), FadeOut(statement), runtime = 1)
        self.wait(1)

        shape = Polygon(1.5*RIGHT, 0.5*LEFT+DOWN, 1.5*LEFT, 0.5*LEFT+UP, color=BLUE, fill_opacity=0.3)

        self.play(DrawBorderThenFill(shape), runtime = 1)
        self.wait(1)
        