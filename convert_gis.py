import re

inputFile = "backup-0225-GIS.sql"
outputFile = "insert_gis_layers_sqlserver.sql"

# Regex to capture the values inside INSERT INTO public.gis_layers VALUES (...);
# We need to handle strings that might contain commas
# We'll just read line by line from L40 to L229
with open(inputFile, "r", encoding="utf-8") as f:
    lines = f.readlines()

output_lines = []
output_lines.append("USE [aims];")
output_lines.append("GO")
output_lines.append("SET IDENTITY_INSERT [dbo].[gis_layers] ON;")
output_lines.append("GO")

# Target lines: index 39 to 228 (1-indexed 40 to 229)
target_lines = lines[39:229]
for line in target_lines:
    if line.startswith("INSERT INTO public.gis_layers VALUES"):
        # extract the value tuple which is everything between VALUES ( and ); at the end
        match = re.search(r"VALUES\s*\((.*)\);", line)
        if match:
            inner = match.group(1)
            # Use regex to find all arguments.
            # Arguments are either a number or a single-quoted string.
            # Pattern: \d+ or '(?:''|[^'])*'
            # Wait, geo_json might be long, but python's re can handle it
            args = []
            for token in re.finditer(r"(\d+)|('(?:''|[^'])*')", inner):
                args.append(token.group(0))
            
            if len(args) >= 8:
                id_val = args[0]
                layer_name = args[1]
                geo_json = args[2]
                updated_at = args[4]
                group_type = args[5]
                color = args[7]
                
                new_insert = f"INSERT INTO [dbo].[gis_layers] ([id], [layer_name], [geo_json], [updated_at], [group_type], [color]) VALUES ({id_val}, {layer_name}, {geo_json}, {updated_at}, {group_type}, {color});"
                output_lines.append(new_insert)

output_lines.append("GO")
output_lines.append("SET IDENTITY_INSERT [dbo].[gis_layers] OFF;")
output_lines.append("GO")

with open(outputFile, "w", encoding="utf-8") as f:
    f.write("\n".join(output_lines))

print(f"Created {outputFile} with {len(output_lines)-6} insert statements.")
