import os
import re
from datetime import datetime

class PrizeBond:
    def __init__(self):
        self.DrawBondValue = None
        self.DrawCity = None
        self.DrawNumber = None
        self.DrawDate = None
        self.FirstWinnerBondPrize = None
        self.FirstWinnerBondNumber = None
        self.SecondWinnerBondPrize = None
        self.SecondWinnerBondNumbers = []
        self.ThirdWinnerBondPrize = None
        self.ThirdWinnerBondNumbers = []

def read_file_line_by_line():
    root_folder = r"C:\Users\HP 450 G5\source\repos\PrizeBondReader\PrizeBondReader"
    text_file = r"C:\Users\win 10\Documents\Project\Prizbopk\Prizbo.TxtReaderConsoleApp\PrizeBondReader\01-10-2019-Rs-15000.txt"
    file_content = ""
    draw_information = PrizeBond()
    first_winner_read = second_winner_read = third_winner_read = False

    if os.path.exists(text_file):
        with open(text_file, 'r') as file:
            lines = file.readlines()

            for line in lines:
                line_value = line.lower().strip()

                if "draw of" in line_value:
                    draw_value = ''.join(filter(str.isdigit, line_value))
                    draw_information.DrawBondValue = int(draw_value)
                elif "held at" in line_value:
                    draw_city_start_index = line_value.find("at")
                    draw_information.DrawCity = line_value[draw_city_start_index + 3:].upper()
                elif "draw no" in line_value:
                    draw_number = ''.join(filter(str.isdigit, line_value))
                    draw_information.DrawNumber = int(draw_number)
                elif "date" in line_value:
                    draw_date = ''.join(c for c in line if c.isdigit() or c == '/')
                    draw_information.DrawDate = datetime.strptime(draw_date, '%m/%d/%Y')
                elif "first prize" in line_value:
                    first_prize = ''.join(filter(str.isdigit, line_value))
                    draw_information.FirstWinnerBondPrize = int(first_prize)
                    first_winner_read = True
                elif "second prize" in line_value:
                    second_prize = ''.join(filter(str.isdigit, line_value))
                    draw_information.SecondWinnerBondPrize = int(second_prize)
                    second_winner_read = True
                elif "third prize" in line_value:
                    third_prize = ''.join(filter(str.isdigit, line_value))
                    draw_information.ThirdWinnerBondPrize = int(third_prize)
                    third_winner_read = True
                elif not line_value.startswith("------------") and line.strip():
                    if first_winner_read and not second_winner_read and not third_winner_read:
                        if line.isdigit():
                            draw_information.FirstWinnerBondNumber = line.strip()
                    elif first_winner_read and second_winner_read and not third_winner_read:
                        second_winner_numbers = [num for num in re.split(r'\s+', line.strip()) if num.isdigit()]
                        draw_information.SecondWinnerBondNumbers.extend(second_winner_numbers)
                    elif first_winner_read and second_winner_read and third_winner_read:
                        third_winner_numbers = [num for num in re.split(r'\s+', line.strip()) if num.isdigit()]
                        draw_information.ThirdWinnerBondNumbers.extend(third_winner_numbers)
                file_content += line
    return file_content, draw_information

def print_bond(prize_bond):
    print(f"Prize Bond Value is {prize_bond.DrawBondValue}")
    print(f"Prize Bond City is {prize_bond.DrawCity}")
    print(f"Prize Bond Draw Number is {prize_bond.DrawNumber}")
    print(f"Prize Bond Draw Date is {prize_bond.DrawDate.strftime('%m/%d/%Y')}")
    print(f"Prize Bond First Winner Bond Prize is {prize_bond.FirstWinnerBondPrize}")
    print(f"Prize Bond First Winner Bond Number is {prize_bond.FirstWinnerBondNumber}")
    print(f"Prize Bond Second Winner Bond Prize is {prize_bond.SecondWinnerBondPrize}")
    print(f"Prize Bond Second Winner Bond Numbers is {', '.join(prize_bond.SecondWinnerBondNumbers)}")
    print(f"Prize Bond Third Winner Bond Prize is {prize_bond.ThirdWinnerBondPrize}")
    print(f"Prize Bond Third Winner Bond Numbers is {', '.join(prize_bond.ThirdWinnerBondNumbers)}")

def is_valid_integer_string(data):
    return data.isdigit()

if __name__ == "__main__":
    file_content, draw_info = read_file_line_by_line()
    print_bond(draw_info)
